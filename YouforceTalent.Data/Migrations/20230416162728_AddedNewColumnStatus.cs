using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YouforceTalent.TenantData.Migrations;

/// <inheritdoc />
public partial class AddedNewColumnStatus : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_EmploymentReviews_Term_TermId",
            table: "EmploymentReviews");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Term",
            table: "Term");

        migrationBuilder.RenameTable(
            name: "Term",
            newName: "Terms");

        migrationBuilder.AddColumn<string>(
            name: "Description",
            table: "EmploymentReviewStatus",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.AddPrimaryKey(
            name: "PK_Terms",
            table: "Terms",
            column: "Id");

        migrationBuilder.UpdateData(
            table: "EmploymentReviewStatus",
            keyColumn: "Id",
            keyValue: 1,
            columns: new[] { "Description", "Name" },
            values: new object[] { "First review meeting started", "First Review" });

        migrationBuilder.UpdateData(
            table: "EmploymentReviewStatus",
            keyColumn: "Id",
            keyValue: 2,
            columns: new[] { "Description", "Name" },
            values: new object[] { "First review meeting completed", "First Review" });

        migrationBuilder.UpdateData(
            table: "EmploymentReviewStatus",
            keyColumn: "Id",
            keyValue: 3,
            columns: new[] { "Description", "Name" },
            values: new object[] { "Second review meeting started", "Second Review" });

        migrationBuilder.UpdateData(
            table: "EmploymentReviewStatus",
            keyColumn: "Id",
            keyValue: 4,
            columns: new[] { "Description", "Name" },
            values: new object[] { "Second review meeting completed", "Second Review" });

        migrationBuilder.UpdateData(
            table: "EmploymentReviewStatus",
            keyColumn: "Id",
            keyValue: 5,
            columns: new[] { "Description", "Name" },
            values: new object[] { "Third review meeting started", "Third Review" });

        migrationBuilder.UpdateData(
            table: "EmploymentReviewStatus",
            keyColumn: "Id",
            keyValue: 6,
            columns: new[] { "Description", "Name" },
            values: new object[] { "Third review meeting completed", "Third Review" });

        migrationBuilder.UpdateData(
            table: "EmploymentReviewStatus",
            keyColumn: "Id",
            keyValue: 7,
            columns: new[] { "Description", "Name" },
            values: new object[] { "Fourth review meeting started", "Forth Review" });

        migrationBuilder.UpdateData(
            table: "EmploymentReviewStatus",
            keyColumn: "Id",
            keyValue: 8,
            columns: new[] { "Description", "Name" },
            values: new object[] { "Fourth review meeting completed", "Forth Review" });

        migrationBuilder.UpdateData(
            table: "ReviewItems",
            keyColumn: "Id",
            keyValue: 1,
            columns: new[] { "CreateDate", "UpdateDate" },
            values: new object[] { new DateTime(2023, 4, 16, 19, 27, 27, 881, DateTimeKind.Local).AddTicks(130), new DateTime(2023, 4, 16, 19, 27, 27, 881, DateTimeKind.Local).AddTicks(164) });

        migrationBuilder.UpdateData(
            table: "ReviewItems",
            keyColumn: "Id",
            keyValue: 2,
            columns: new[] { "CreateDate", "UpdateDate" },
            values: new object[] { new DateTime(2023, 4, 16, 19, 27, 27, 881, DateTimeKind.Local).AddTicks(167), new DateTime(2023, 4, 16, 19, 27, 27, 881, DateTimeKind.Local).AddTicks(169) });

        migrationBuilder.UpdateData(
            table: "ReviewItems",
            keyColumn: "Id",
            keyValue: 3,
            columns: new[] { "CreateDate", "UpdateDate" },
            values: new object[] { new DateTime(2023, 4, 16, 19, 27, 27, 881, DateTimeKind.Local).AddTicks(171), new DateTime(2023, 4, 16, 19, 27, 27, 881, DateTimeKind.Local).AddTicks(173) });

        migrationBuilder.UpdateData(
            table: "ReviewItems",
            keyColumn: "Id",
            keyValue: 4,
            columns: new[] { "CreateDate", "UpdateDate" },
            values: new object[] { new DateTime(2023, 4, 16, 19, 27, 27, 881, DateTimeKind.Local).AddTicks(175), new DateTime(2023, 4, 16, 19, 27, 27, 881, DateTimeKind.Local).AddTicks(177) });

        migrationBuilder.UpdateData(
            table: "ReviewItems",
            keyColumn: "Id",
            keyValue: 5,
            columns: new[] { "CreateDate", "UpdateDate" },
            values: new object[] { new DateTime(2023, 4, 16, 19, 27, 27, 881, DateTimeKind.Local).AddTicks(179), new DateTime(2023, 4, 16, 19, 27, 27, 881, DateTimeKind.Local).AddTicks(180) });

        migrationBuilder.UpdateData(
            table: "ReviewTemplates",
            keyColumn: "Id",
            keyValue: 1,
            columns: new[] { "CreateDate", "UpdateDate" },
            values: new object[] { new DateTime(2023, 4, 16, 16, 27, 27, 881, DateTimeKind.Utc).AddTicks(385), new DateTime(2023, 4, 16, 16, 27, 27, 881, DateTimeKind.Utc).AddTicks(385) });

        migrationBuilder.AddForeignKey(
            name: "FK_EmploymentReviews_Terms_TermId",
            table: "EmploymentReviews",
            column: "TermId",
            principalTable: "Terms",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_EmploymentReviews_Terms_TermId",
            table: "EmploymentReviews");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Terms",
            table: "Terms");

        migrationBuilder.DropColumn(
            name: "Description",
            table: "EmploymentReviewStatus");

        migrationBuilder.RenameTable(
            name: "Terms",
            newName: "Term");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Term",
            table: "Term",
            column: "Id");

        migrationBuilder.UpdateData(
            table: "EmploymentReviewStatus",
            keyColumn: "Id",
            keyValue: 1,
            column: "Name",
            value: "First review meeting started");

        migrationBuilder.UpdateData(
            table: "EmploymentReviewStatus",
            keyColumn: "Id",
            keyValue: 2,
            column: "Name",
            value: "First review meeting completed");

        migrationBuilder.UpdateData(
            table: "EmploymentReviewStatus",
            keyColumn: "Id",
            keyValue: 3,
            column: "Name",
            value: "Second review meeting started");

        migrationBuilder.UpdateData(
            table: "EmploymentReviewStatus",
            keyColumn: "Id",
            keyValue: 4,
            column: "Name",
            value: "Second review meeting completed");

        migrationBuilder.UpdateData(
            table: "EmploymentReviewStatus",
            keyColumn: "Id",
            keyValue: 5,
            column: "Name",
            value: "Third review meeting started");

        migrationBuilder.UpdateData(
            table: "EmploymentReviewStatus",
            keyColumn: "Id",
            keyValue: 6,
            column: "Name",
            value: "Third review meeting completed");

        migrationBuilder.UpdateData(
            table: "EmploymentReviewStatus",
            keyColumn: "Id",
            keyValue: 7,
            column: "Name",
            value: "Fourth review meeting started");

        migrationBuilder.UpdateData(
            table: "EmploymentReviewStatus",
            keyColumn: "Id",
            keyValue: 8,
            column: "Name",
            value: "Fourth review meeting completed");

        migrationBuilder.UpdateData(
            table: "ReviewItems",
            keyColumn: "Id",
            keyValue: 1,
            columns: new[] { "CreateDate", "UpdateDate" },
            values: new object[] { new DateTime(2023, 4, 16, 15, 8, 4, 852, DateTimeKind.Local).AddTicks(2507), new DateTime(2023, 4, 16, 15, 8, 4, 852, DateTimeKind.Local).AddTicks(2537) });

        migrationBuilder.UpdateData(
            table: "ReviewItems",
            keyColumn: "Id",
            keyValue: 2,
            columns: new[] { "CreateDate", "UpdateDate" },
            values: new object[] { new DateTime(2023, 4, 16, 15, 8, 4, 852, DateTimeKind.Local).AddTicks(2541), new DateTime(2023, 4, 16, 15, 8, 4, 852, DateTimeKind.Local).AddTicks(2542) });

        migrationBuilder.UpdateData(
            table: "ReviewItems",
            keyColumn: "Id",
            keyValue: 3,
            columns: new[] { "CreateDate", "UpdateDate" },
            values: new object[] { new DateTime(2023, 4, 16, 15, 8, 4, 852, DateTimeKind.Local).AddTicks(2544), new DateTime(2023, 4, 16, 15, 8, 4, 852, DateTimeKind.Local).AddTicks(2546) });

        migrationBuilder.UpdateData(
            table: "ReviewItems",
            keyColumn: "Id",
            keyValue: 4,
            columns: new[] { "CreateDate", "UpdateDate" },
            values: new object[] { new DateTime(2023, 4, 16, 15, 8, 4, 852, DateTimeKind.Local).AddTicks(2548), new DateTime(2023, 4, 16, 15, 8, 4, 852, DateTimeKind.Local).AddTicks(2550) });

        migrationBuilder.UpdateData(
            table: "ReviewItems",
            keyColumn: "Id",
            keyValue: 5,
            columns: new[] { "CreateDate", "UpdateDate" },
            values: new object[] { new DateTime(2023, 4, 16, 15, 8, 4, 852, DateTimeKind.Local).AddTicks(2552), new DateTime(2023, 4, 16, 15, 8, 4, 852, DateTimeKind.Local).AddTicks(2554) });

        migrationBuilder.UpdateData(
            table: "ReviewTemplates",
            keyColumn: "Id",
            keyValue: 1,
            columns: new[] { "CreateDate", "UpdateDate" },
            values: new object[] { new DateTime(2023, 4, 16, 12, 8, 4, 852, DateTimeKind.Utc).AddTicks(2777), new DateTime(2023, 4, 16, 12, 8, 4, 852, DateTimeKind.Utc).AddTicks(2778) });

        migrationBuilder.AddForeignKey(
            name: "FK_EmploymentReviews_Term_TermId",
            table: "EmploymentReviews",
            column: "TermId",
            principalTable: "Term",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
