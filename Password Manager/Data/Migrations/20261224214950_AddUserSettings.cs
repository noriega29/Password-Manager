using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Password_Manager.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUserSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserSettings",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    SoundsMuted = table.Column<bool>(type: "INTEGER", nullable: false),
                    SoundVolume = table.Column<int>(type: "INTEGER", nullable: false),
                    GeneratorLength = table.Column<int>(type: "INTEGER", nullable: false),
                    GeneratorUppercase = table.Column<bool>(type: "INTEGER", nullable: false),
                    GeneratorLowercase = table.Column<bool>(type: "INTEGER", nullable: false),
                    GeneratorNumbers = table.Column<bool>(type: "INTEGER", nullable: false),
                    GeneratorSymbols = table.Column<bool>(type: "INTEGER", nullable: false),
                    ThemeId = table.Column<string>(type: "TEXT", nullable: false),
                    AccentId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSettings", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_UserSettings_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserSettings");
        }
    }
}
