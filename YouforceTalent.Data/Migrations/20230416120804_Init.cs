using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace YouforceTalent.TenantData.Migrations;

/// <inheritdoc />
public partial class Init : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Employees",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Surname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Active = table.Column<bool>(type: "bit", nullable: false),
                CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Employees", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "EmploymentReviewStatus",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EmploymentReviewStatus", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "EmploymentReviewStatusHistory",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                EmploymentReviewId = table.Column<int>(type: "int", nullable: false),
                StatusId = table.Column<int>(type: "int", nullable: false),
                CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EmploymentReviewStatusHistory", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ReviewItemTypes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Text = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ReviewItemTypes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ReviewTemplates",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Cycle = table.Column<int>(type: "int", nullable: false),
                Active = table.Column<bool>(type: "bit", nullable: false),
                CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ReviewTemplates", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Term",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Active = table.Column<bool>(type: "bit", nullable: false),
                Actual = table.Column<bool>(type: "bit", nullable: false),
                CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Term", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Employments",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                EmployeeId = table.Column<int>(type: "int", nullable: false),
                CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Employments", x => x.Id);
                table.ForeignKey(
                    name: "FK_Employments_Employees_EmployeeId",
                    column: x => x.EmployeeId,
                    principalTable: "Employees",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ReviewItems",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Active = table.Column<bool>(type: "bit", nullable: false),
                ReviewItemTypeId = table.Column<int>(type: "int", nullable: false),
                CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ReviewItems", x => x.Id);
                table.ForeignKey(
                    name: "FK_ReviewItems_ReviewItemTypes_ReviewItemTypeId",
                    column: x => x.ReviewItemTypeId,
                    principalTable: "ReviewItemTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "EmploymentReviews",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ReviewTemplateId = table.Column<int>(type: "int", nullable: false),
                EmploymentId = table.Column<int>(type: "int", nullable: false),
                TermId = table.Column<int>(type: "int", nullable: false),
                EmploymentReviewStatusId = table.Column<int>(type: "int", nullable: false),
                CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EmploymentReviews", x => x.Id);
                table.ForeignKey(
                    name: "FK_EmploymentReviews_EmploymentReviewStatus_EmploymentReviewStatusId",
                    column: x => x.EmploymentReviewStatusId,
                    principalTable: "EmploymentReviewStatus",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_EmploymentReviews_Employments_EmploymentId",
                    column: x => x.EmploymentId,
                    principalTable: "Employments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_EmploymentReviews_ReviewTemplates_ReviewTemplateId",
                    column: x => x.ReviewTemplateId,
                    principalTable: "ReviewTemplates",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_EmploymentReviews_Term_TermId",
                    column: x => x.TermId,
                    principalTable: "Term",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ReviewItemData",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ReviewItemId = table.Column<int>(type: "int", nullable: false),
                Value = table.Column<string>(type: "nvarchar(max)", nullable: true),
                OrderBy = table.Column<int>(type: "int", nullable: false),
                Active = table.Column<bool>(type: "bit", nullable: false),
                CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ReviewItemData", x => x.Id);
                table.ForeignKey(
                    name: "FK_ReviewItemData_ReviewItems_ReviewItemId",
                    column: x => x.ReviewItemId,
                    principalTable: "ReviewItems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ReviewTemplateItems",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ReviewItemId = table.Column<int>(type: "int", nullable: false),
                ReviewTemplateId = table.Column<int>(type: "int", nullable: false),
                CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ReviewTemplateItems", x => x.Id);
                table.ForeignKey(
                    name: "FK_ReviewTemplateItems_ReviewItems_ReviewItemId",
                    column: x => x.ReviewItemId,
                    principalTable: "ReviewItems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ReviewTemplateItems_ReviewTemplates_ReviewTemplateId",
                    column: x => x.ReviewTemplateId,
                    principalTable: "ReviewTemplates",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "Employees",
            columns: new[] { "Id", "Active", "CreateDate", "Name", "Surname", "UpdateDate" },
            values: new object[] { 1, false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Micha", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

        migrationBuilder.InsertData(
            table: "EmploymentReviewStatus",
            columns: new[] { "Id", "Name" },
            values: new object[,]
            {
                { 1, "First review meeting started" },
                { 2, "First review meeting completed" },
                { 3, "Second review meeting started" },
                { 4, "Second review meeting completed" },
                { 5, "Third review meeting started" },
                { 6, "Third review meeting completed" },
                { 7, "Fourth review meeting started" },
                { 8, "Fourth review meeting completed" }
            });

        migrationBuilder.InsertData(
            table: "ReviewItemTypes",
            columns: new[] { "Id", "Text" },
            values: new object[,]
            {
                { 1, "TextBox" },
                { 2, "Editor" },
                { 3, "Checkbox" },
                { 4, "RadioButton" },
                { 5, "Dropdownlist" },
                { 6, "Start" },
                { 7, "Smile" },
                { 8, "NumericUpDown" }
            });

        migrationBuilder.InsertData(
            table: "ReviewTemplates",
            columns: new[] { "Id", "Active", "CreateDate", "Cycle", "Name", "UpdateDate" },
            values: new object[] { 1, true, new DateTime(2023, 4, 16, 12, 8, 4, 852, DateTimeKind.Utc).AddTicks(2777), 4, "DEFAULT", new DateTime(2023, 4, 16, 12, 8, 4, 852, DateTimeKind.Utc).AddTicks(2778) });

        migrationBuilder.InsertData(
            table: "ReviewItems",
            columns: new[] { "Id", "Active", "CreateDate", "Description", "ReviewItemTypeId", "Title", "UpdateDate" },
            values: new object[,]
            {
                { 1, true, new DateTime(2023, 4, 16, 15, 8, 4, 852, DateTimeKind.Local).AddTicks(2507), "It is shown by default, until the collapse plugin adds the appropriate classes that we use to style each element. These classes control the overall appearance, as well as the showing and hiding via CSS transitions. You can modify any of this with custom CSS or overriding our default variables. It's also worth noting that just about any HTML can go within the .accordion-body, though the transition does limit overflow\r\n", 1, "Can you evaluate Visma Rate from 1 to 10?", new DateTime(2023, 4, 16, 15, 8, 4, 852, DateTimeKind.Local).AddTicks(2537) },
                { 2, true, new DateTime(2023, 4, 16, 15, 8, 4, 852, DateTimeKind.Local).AddTicks(2541), "Dividers are automatically added in CSS through ::before and content. They can be changed by modifying a local CSS custom property --bs-breadcrumb-divider, or through the $breadcrumb-divider Sass variable — and $breadcrumb-divider-flipped for its RTL counterpart, if needed. We default to our Sass variable, which is set as a fallback to the custom property. This way, you get a global divider that you can override without recompiling CSS at any time.", 1, "Where you will be after 5 years?", new DateTime(2023, 4, 16, 15, 8, 4, 852, DateTimeKind.Local).AddTicks(2542) },
                { 3, true, new DateTime(2023, 4, 16, 15, 8, 4, 852, DateTimeKind.Local).AddTicks(2544), "Cards are built with as little markup and styles as possible, but still manage to deliver a ton of control and customization. Built with flexbox, they offer easy alignment and mix well with other Bootstrap components. They have no margin by default, so use spacing utilities as needed.\r\n\r\nBelow is an example of a basic card with mixed content and a fixed width. Cards have no fixed width to start, so they’ll naturally fill the full width of its parent element. This is easily customized with our various sizing options.", 1, "Tell me about your self.", new DateTime(2023, 4, 16, 15, 8, 4, 852, DateTimeKind.Local).AddTicks(2546) },
                { 4, true, new DateTime(2023, 4, 16, 15, 8, 4, 852, DateTimeKind.Local).AddTicks(2548), "We use a large block of connected links for our pagination, making links hard to miss and easily scalable—all while providing large hit areas. Pagination is built with list HTML elements so screen readers can announce the number of available links. Use a wrapping <nav> element to identify it as a navigation section to screen readers and other assistive technologies.\r\n", 1, "Which countries you have been so far?", new DateTime(2023, 4, 16, 15, 8, 4, 852, DateTimeKind.Local).AddTicks(2550) },
                { 5, true, new DateTime(2023, 4, 16, 15, 8, 4, 852, DateTimeKind.Local).AddTicks(2552), "We use a large block of connected links for our pagination, making links hard to miss and easily scalable—all while providing large hit areas. Pagination is built with list HTML elements so screen readers can announce the number of available links. Use a wrapping <nav> element to identify it as a navigation section to screen readers and other assistive technologies.", 1, "What is your name?", new DateTime(2023, 4, 16, 15, 8, 4, 852, DateTimeKind.Local).AddTicks(2554) }
            });

        migrationBuilder.CreateIndex(
            name: "IX_EmploymentReviews_EmploymentId",
            table: "EmploymentReviews",
            column: "EmploymentId");

        migrationBuilder.CreateIndex(
            name: "IX_EmploymentReviews_EmploymentReviewStatusId",
            table: "EmploymentReviews",
            column: "EmploymentReviewStatusId");

        migrationBuilder.CreateIndex(
            name: "IX_EmploymentReviews_ReviewTemplateId",
            table: "EmploymentReviews",
            column: "ReviewTemplateId");

        migrationBuilder.CreateIndex(
            name: "IX_EmploymentReviews_TermId",
            table: "EmploymentReviews",
            column: "TermId");

        migrationBuilder.CreateIndex(
            name: "IX_Employments_EmployeeId",
            table: "Employments",
            column: "EmployeeId");

        migrationBuilder.CreateIndex(
            name: "IX_ReviewItemData_ReviewItemId",
            table: "ReviewItemData",
            column: "ReviewItemId");

        migrationBuilder.CreateIndex(
            name: "IX_ReviewItems_ReviewItemTypeId",
            table: "ReviewItems",
            column: "ReviewItemTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_ReviewTemplateItems_ReviewItemId",
            table: "ReviewTemplateItems",
            column: "ReviewItemId");

        migrationBuilder.CreateIndex(
            name: "IX_ReviewTemplateItems_ReviewTemplateId",
            table: "ReviewTemplateItems",
            column: "ReviewTemplateId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "EmploymentReviews");

        migrationBuilder.DropTable(
            name: "EmploymentReviewStatusHistory");

        migrationBuilder.DropTable(
            name: "ReviewItemData");

        migrationBuilder.DropTable(
            name: "ReviewTemplateItems");

        migrationBuilder.DropTable(
            name: "EmploymentReviewStatus");

        migrationBuilder.DropTable(
            name: "Employments");

        migrationBuilder.DropTable(
            name: "Term");

        migrationBuilder.DropTable(
            name: "ReviewItems");

        migrationBuilder.DropTable(
            name: "ReviewTemplates");

        migrationBuilder.DropTable(
            name: "Employees");

        migrationBuilder.DropTable(
            name: "ReviewItemTypes");
    }
}
