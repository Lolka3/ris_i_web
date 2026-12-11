<script setup>
import { onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import { createTicket, getDisciplines, ApiError } from '../api/tickets'
import { upsertItem } from '../ticketsStore'

const router = useRouter()

const form = ref({ title: '', disciplineId: 0, description: '' })
const errors = ref({ title: '', disciplineId: '', description: '' })
const disciplines = ref([])
const isLoadingDisciplines = ref(true)
const disciplineLoadError = ref('')

const isSubmitting = ref(false)
const submitError = ref('')

async function loadDisciplines() {
  isLoadingDisciplines.value = true
  disciplineLoadError.value = ''
  try {
    disciplines.value = await getDisciplines()
    if (disciplines.value.length === 0) {
      disciplineLoadError.value = 'В справочнике нет дисциплин. Создание заявки недоступно.'
    }
  } catch (err) {
    disciplineLoadError.value = messageFor(err)
  } finally {
    isLoadingDisciplines.value = false
  }
}

onMounted(loadDisciplines)

function validate() {
  errors.value = { title: '', disciplineId: '', description: '' }

  const title = form.value.title.trim()
  if (title.length < 5 || title.length > 80) {
    errors.value.title = 'Тема заявки: от 5 до 80 символов'
  }

  const disciplineId = form.value.disciplineId
  if (!Number.isInteger(disciplineId) || disciplineId <= 0) {
    errors.value.disciplineId = 'Дисциплина: целое число больше нуля'
  }

  const description = form.value.description.trim()
  if (description.length < 10 || description.length > 500) {
    errors.value.description = 'Описание: от 10 до 500 символов'
  }

  return !errors.value.title && !errors.value.disciplineId && !errors.value.description
}

function messageFor(err) {
  if (err instanceof ApiError) {
    if (err.kind === 'network') return 'Нет связи с сервером'
    if (err.status === 401) return 'Войдите в систему, чтобы создать заявку'
    if (err.status === 403) return 'Создавать заявки может только студент'
    if (err.status === 400) return err.message || 'Проверьте поля'
    if (err.status >= 500) return 'Сервер не смог обработать запрос'
    return err.message
  }
  return 'Неизвестная ошибка'
}

async function onCreate() {
  if (isSubmitting.value) return 
  if (!validate()) return

  isSubmitting.value = true
  submitError.value = ''
  try {
    const created = await createTicket({
      title: form.value.title.trim(),
      disciplineId: form.value.disciplineId,
      description: form.value.description.trim(),
    })

    upsertItem(created)

    form.value = { title: '', disciplineId: 0, description: '' }
    router.push('/')
  } catch (err) {
    submitError.value = messageFor(err)
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <div>
    <h1>Новая заявка</h1>

    <form @submit.prevent="onCreate" novalidate>
      <div class="form-group">
        <label for="title">Тема заявки (5–80 символов)</label>
        <input
          id="title"
          name="title"
          v-model="form.title"
          autofocus
          placeholder="Например, Пересдача после болезни"
        />
        <p v-if="errors.title" class="error">{{ errors.title }}</p>
      </div>

      <div class="form-group">
        <label for="disciplineId">Дисциплина</label>
        <select
          id="disciplineId"
          name="disciplineId"
          :disabled="isLoadingDisciplines || !!disciplineLoadError"
          v-model.number="form.disciplineId"
        >
          <option value="0" disabled>— выберите дисциплину —</option>
          <option v-for="discipline in disciplines" :key="discipline.id" :value="discipline.id">
            {{ discipline.name }}
          </option>
        </select>
        <p v-if="isLoadingDisciplines" class="loading" role="status">
          Загружаем справочник дисциплин…
        </p>
        <p v-if="disciplineLoadError" class="error" role="alert">
          {{ disciplineLoadError }}
          <button type="button" :disabled="isLoadingDisciplines" @click="loadDisciplines">
            Повторить
          </button>
        </p>
        <p v-if="errors.disciplineId" class="error">{{ errors.disciplineId }}</p>
      </div>

      <div class="form-group">
        <label for="description">Описание (10–500 символов)</label>
        <textarea
          id="description"
          name="description"
          v-model="form.description"
          placeholder="Пропустил экзамен по болезни, есть справка"
        ></textarea>
        <p v-if="errors.description" class="error">{{ errors.description }}</p>
      </div>

      <p v-if="submitError" class="error submit-error">{{ submitError }}</p>

      <button
        type="submit"
        class="submit-btn"
        :disabled="isSubmitting || isLoadingDisciplines || !!disciplineLoadError"
      >
        {{ isSubmitting ? 'Создаём…' : 'Создать' }}
      </button>
    </form>
  </div>
</template>

<style scoped>
form {
  display: flex;
  flex-direction: column;
  gap: 16px;
  max-width: 450px;
  background: #fff;
  padding: 24px;
  border-radius: 8px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.08);
}
.form-group {
  display: flex;
  flex-direction: column;
  gap: 6px;
}
label {
  font-weight: 500;
  color: #444;
  font-size: 14px;
}
input,
textarea,
select {
  font: inherit;
  padding: 10px 12px;
  border: 1px solid #ccc;
  border-radius: 6px;
  font-size: 14px;
  background: #fff;
}
input:focus,
textarea:focus,
select:focus {
  outline: none;
  border-color: #4a90e2;
  box-shadow: 0 0 0 3px rgba(74, 144, 226, 0.15);
}
textarea {
  min-height: 100px;
  resize: vertical;
}
.error {
  color: #c0392b;
  font-size: 13px;
  margin: 0;
}
.loading {
  color: #555;
  font-size: 13px;
  margin: 0;
}
.error button {
  margin-left: 8px;
}
.submit-error {
  background: #fdecea;
  padding: 10px 12px;
  border-radius: 6px;
}
.submit-btn {
  background: #4a90e2;
  color: #fff;
  border: none;
  cursor: pointer;
  font-weight: 600;
  padding: 12px;
  border-radius: 6px;
  font-size: 15px;
}
.submit-btn:hover:not(:disabled) {
  background: #357abd;
}
.submit-btn:disabled {
  background: #9bbde8;
  cursor: not-allowed;
}
</style>