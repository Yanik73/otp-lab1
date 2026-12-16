using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AthleteHousing.Data.Migrations
{
    /// <inheritdoc />
    public partial class CreateMovementViews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE VIEW "CheckIns" AS
                SELECT "Id" AS "PlacementId", "RoomId", check_in AS "Date" FROM "Placements";

                CREATE VIEW "CheckOuts" AS
                SELECT "Id" AS "PlacementId", "RoomId", check_out AS "Date" FROM "Placements";
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP VIEW "CheckOuts";
                DROP VIEW "CheckIns";
                """);
        }
    }
}
