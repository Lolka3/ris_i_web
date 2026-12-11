<script setup>
import { ref } from 'vue'
import { ApiError, claimTicket, resetTicketAssignment, scheduleTicket } from '../api/tickets'

defineProps({
  items: { type: Array, required: true },
  currentUserId: { type: Number, required: true },
  userRole: { type: String, required: true },
})

const emit = defineEmits(['updated'])

const statusLabels = {
  New: 'Новая',
  InProgress: 'Назначена дата',
  Closed: 'Принята',
  Cancelled: 'Отменена',
}

const activeAppointmentId = ref(null)
const appointment = ref({ retakeDate: '', retakeTime: '', audience: '' })
const busyId = ref(null)
const actionError = ref('')

function formatStatus(item) {
  const label = statusLabels[item.status] || item.status
  if (item.status !== 'InProgress' || !item.retakeDate || !item.retakeTime || !item.audience) {
    return label
  }

  const [year, month, day] = item.retakeDate.split('-')
  return `${label} (${day}.${month}.${year} в ${item.retakeTime.slice(0, 5)}, ауд. ${item.audience})`
}

function beginScheduling(item) {
  actionError.value = ''
  activeAppointmentId.value = item.id
  appointment.value = { retakeDate: '', retakeTime: '', audience: '' }
}

function messageFor(error) {
  if (error instanceof ApiError) {
    if (error.kind === 'network') return 'Нет связи с сервером'
    if (error.status === 401) return 'Войдите в систему'
    if (error.status === 403) return 'Недостаточно прав для этого действия'
    if (error.status === 409) return 'Заявка уже изменена или недоступна'
    return error.message
  }
  return 'Не удалось изменить заявку'
}

async function runAction(id, action) {
  actionError.value = ''
  busyId.value = id
  try {
    await action()
    activeAppointmentId.value = null
    emit('updated')
  } catch (error) {
    actionError.value = messageFor(error)
  } finally {
    busyId.value = null
  }
}

function claim(item) {
  return runAction(item.id, () => claimTicket(item.id))
}

function schedule(item) {
  return runAction(item.id, () => scheduleTicket(item.id, appointment.value))
}

function resetAssignment(item) {
  if (!window.confirm(
    `Вернуть заявку №${item.number} в статус «Новая»? Исполнитель и расписание будут очищены.`
  )) {
    return
  }
  return runAction(item.id, () => resetTicketAssignment(item.id))
}
</script>

<template>
  <div>
    <p v-if="actionError" class="action-error" role="alert">{{ actionError }}</p>
    <table>
      <thead>
        <tr>
          <th>ID</th>
          <th>Номер</th>
          <th>Тема</th>
          <th>Описание</th>
          <th>Дисциплина</th>
          <th>Статус</th>
          <th>Действие</th>
        </tr>
      </thead>
      <tbody>
        <template v-for="item in items" :key="item.id">
          <tr>
            <td>{{ item.id }}</td>
            <td>{{ item.number }}</td>
            <td>{{ item.title }}</td>
            <td>{{ item.description }}</td>
            <td>{{ item.disciplineName }}</td>
            <td>{{ formatStatus(item) }}</td>
            <td class="actions">
              <button
                v-if="userRole === 'Teacher' && item.status === 'New' && item.assigneeUserId === null"
                type="button"
                :disabled="busyId === item.id"
                @click="claim(item)"
              >
                {{ busyId === item.id ? 'Берём…' : 'Взять заявку' }}
              </button>
              <button
                v-else-if="userRole === 'Teacher' && item.status === 'New' && item.assigneeUserId === currentUserId"
                type="button"
                :disabled="busyId === item.id"
                @click="beginScheduling(item)"
              >
                Назначить дату
              </button>
              <span
                v-else-if="userRole === 'Teacher' && item.status === 'New' && item.assigneeUserId !== null"
              >
                Уже взята
              </span>
              <button
                v-else-if="userRole === 'Admin' && item.status === 'InProgress'"
                type="button"
                :disabled="busyId === item.id"
                @click="resetAssignment(item)"
              >
                {{ busyId === item.id ? 'Сбрасываем…' : 'Вернуть в New' }}
              </button>
            </td>
          </tr>
          <tr v-if="activeAppointmentId === item.id" class="schedule-row">
            <td colspan="7">
              <form class="schedule-form" @submit.prevent="schedule(item)">
                <label>
                  Дата
                  <input v-model="appointment.retakeDate" type="date" required />
                </label>
                <label>
                  Время
                  <input v-model="appointment.retakeTime" type="time" required />
                </label>
                <label>
                  Аудитория
                  <input
                    v-model="appointment.audience"
                    type="text"
                    minlength="1"
                    maxlength="20"
                    required
                  />
                </label>
                <button type="submit" :disabled="busyId === item.id">
                  {{ busyId === item.id ? 'Сохраняем…' : 'Подтвердить' }}
                </button>
                <button type="button" :disabled="busyId === item.id" @click="activeAppointmentId = null">
                  Отмена
                </button>
              </form>
            </td>
          </tr>
        </template>
      </tbody>
    </table>
  </div>
</template>

<style scoped>
table {
  width: 100%;
  border-collapse: collapse;
  background: #fff;
  box-shadow: 0 2px 8px rgba(0,0,0,0.08);
  border-radius: 8px;
  overflow: hidden;
}
th, td {
  padding: 14px 16px;
  text-align: left;
  border-bottom: 1px solid #eee;
}
th {
  background: #f8f9fa;
  font-weight: 600;
}
tr:last-child td { border-bottom: none; }
tr:hover td { background: #fafbfc; }
.actions { white-space: nowrap; }
.actions button, .schedule-form button {
  padding: 8px 10px;
  border: 1px solid #ccc;
  border-radius: 6px;
  background: #f8f9fa;
  cursor: pointer;
}
.actions button:disabled, .schedule-form button:disabled { cursor: wait; opacity: 0.7; }
.schedule-row td { background: #f8f9fa; }
.schedule-form {
  display: flex;
  flex-wrap: wrap;
  align-items: end;
  gap: 12px;
}
.schedule-form label {
  display: flex;
  flex-direction: column;
  gap: 4px;
  font-size: 13px;
}
.schedule-form input {
  padding: 8px;
  border: 1px solid #ccc;
  border-radius: 6px;
  font: inherit;
}
.action-error {
  color: #c0392b;
  padding: 10px;
  background: #fdecea;
  border-radius: 6px;
}
</style>