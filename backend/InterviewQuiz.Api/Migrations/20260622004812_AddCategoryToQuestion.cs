using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InterviewQuiz.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryToQuestion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SessionAnswers_AnswerOptions_SelectedOptionId",
                table: "SessionAnswers");

            migrationBuilder.AlterColumn<Guid>(
                name: "SelectedOptionId",
                table: "SessionAnswers",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Questions",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_SessionAnswers_AnswerOptions_SelectedOptionId",
                table: "SessionAnswers",
                column: "SelectedOptionId",
                principalTable: "AnswerOptions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SessionAnswers_AnswerOptions_SelectedOptionId",
                table: "SessionAnswers");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "Questions");

            migrationBuilder.AlterColumn<Guid>(
                name: "SelectedOptionId",
                table: "SessionAnswers",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "TEXT");

            migrationBuilder.AddForeignKey(
                name: "FK_SessionAnswers_AnswerOptions_SelectedOptionId",
                table: "SessionAnswers",
                column: "SelectedOptionId",
                principalTable: "AnswerOptions",
                principalColumn: "Id");
        }
    }
}
