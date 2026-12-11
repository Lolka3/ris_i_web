using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddTeacherDisciplineAndAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "users_role_check",
                table: "users");

            migrationBuilder.AddColumn<int>(
                name: "discipline_id",
                table: "users",
                type: "integer",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE users AS u
                SET discipline_id = d.id
                FROM disciplines AS d
                WHERE u.login = 'teacher.demo'
                  AND u.role = 'Teacher'
                  AND d.name = 'Математический анализ';

                UPDATE users AS u
                SET discipline_id = d.id
                FROM disciplines AS d
                WHERE u.login = 'teacher.other'
                  AND u.role = 'Teacher'
                  AND d.name = 'Теория вероятностей';
                """);

            migrationBuilder.CreateIndex(
                name: "IX_users_discipline_id",
                table: "users",
                column: "discipline_id");

            migrationBuilder.AddCheckConstraint(
                name: "users_role_check",
                table: "users",
                sql: "\"role\" IN ('Student', 'Teacher', 'HeadOfDepartment', 'Admin')");

            migrationBuilder.AddCheckConstraint(
                name: "users_teacher_discipline_check",
                table: "users",
                sql: "\"role\" <> 'Teacher' OR discipline_id IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_users_disciplines_discipline_id",
                table: "users",
                column: "discipline_id",
                principalTable: "disciplines",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_users_disciplines_discipline_id",
                table: "users");

            migrationBuilder.DropIndex(
                name: "IX_users_discipline_id",
                table: "users");

            migrationBuilder.DropCheckConstraint(
                name: "users_role_check",
                table: "users");

            migrationBuilder.DropCheckConstraint(
                name: "users_teacher_discipline_check",
                table: "users");

            migrationBuilder.DropColumn(
                name: "discipline_id",
                table: "users");

            migrationBuilder.AddCheckConstraint(
                name: "users_role_check",
                table: "users",
                sql: "\"role\" IN ('Student', 'Teacher', 'HeadOfDepartment')");
        }
    }
}
