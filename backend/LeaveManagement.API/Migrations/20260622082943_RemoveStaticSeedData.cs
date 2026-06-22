using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LeaveManagement.API.Migrations
{
    /// <inheritdoc />
    public partial class RemoveStaticSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                DELETE FROM AttendanceCalendarEntries;
                DELETE FROM RefreshTokens;
                DELETE FROM AuditHistories;
                DELETE FROM LeaveRequests;
                DELETE FROM LeaveBalances;
                DELETE FROM BankHolidays;
                DELETE FROM LeaveTypes;
                DELETE FROM Users;
                DELETE FROM Departments;
                DELETE FROM Roles;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "BankHolidays",
                columns: new[] { "Id", "HolidayDate", "HolidayName", "Year" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "New Year", 2026 },
                    { 2, new DateTime(2026, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Independence Day", 2026 }
                });

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "IT" },
                    { 2, "HR" }
                });

            migrationBuilder.InsertData(
                table: "LeaveTypes",
                columns: new[] { "Id", "AllowedDays", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, 20, true, "Annual Leave" },
                    { 2, 5, true, "Sick Leave" },
                    { 3, 10, true, "Casual Leave" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Employee" },
                    { 2, "Manager" },
                    { 3, "HRAdmin" }
                });
        }
    }
}
