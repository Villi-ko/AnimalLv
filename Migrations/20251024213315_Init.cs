using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814

namespace AnimalsApp.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Species",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    LatinName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Species", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Animals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    AvgLifespanYears = table.Column<int>(type: "INTEGER", nullable: true),
                    SpeciesId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Animals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Animals_Species_SpeciesId",
                        column: x => x.SpeciesId,
                        principalTable: "Species",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Facts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AnimalId = table.Column<int>(type: "INTEGER", nullable: false),
                    Text = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Facts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Facts_Animals_AnimalId",
                        column: x => x.AnimalId,
                        principalTable: "Animals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Images",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AnimalId = table.Column<int>(type: "INTEGER", nullable: false),
                    Url = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Caption = table.Column<string>(type: "TEXT", maxLength: 140, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Images", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Images_Animals_AnimalId",
                        column: x => x.AnimalId,
                        principalTable: "Animals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Sources",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AnimalId = table.Column<int>(type: "INTEGER", nullable: false),
                    Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Url = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sources", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sources_Animals_AnimalId",
                        column: x => x.AnimalId,
                        principalTable: "Animals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Species",
                columns: new[] { "Id", "LatinName", "Name" },
                values: new object[,]
                {
                    { 1, "Canis lupus familiaris", "Suns" },
                    { 2, "Felis catus", "Kaķis" },
                    { 3, "Pisces", "Zivs" }
                });

            migrationBuilder.InsertData(
                table: "Animals",
                columns: new[] { "Id", "AvgLifespanYears", "Name", "SpeciesId" },
                values: new object[,]
                {
                    { 1, 10, "Suns", 1 },
                    { 2, 15, "Kaķis", 2 },
                    { 3, 5, "Zivs", 3 }
                });

            migrationBuilder.InsertData(
                table: "Facts",
                columns: new[] { "Id", "AnimalId", "Text" },
                values: new object[,]
                {
                    { 1, 1, "Suns tiek uzskatīts par cilvēka labāko draugu un ir pieradināts ~15 000 gadus atpakaļ." },
                    { 2, 2, "Kaķis ir pieradināts vairāk nekā 9500 gadus atpakaļ un palīdz cilvēkam ar kaitēkļiem." },
                    { 3, 3, "Zivis dzīvo gandrīz visos ūdensbaseinos no okeāna dzīlēm līdz kalnu avotiem." }
                });

            migrationBuilder.InsertData(
                table: "Images",
                columns: new[] { "Id", "AnimalId", "Caption", "Url" },
                values: new object[,]
                {
                    { 1, 1, "Suns", "/img/dogs.jpg" },
                    { 2, 2, "Kaķis", "/img/cats.jpg" },
                    { 3, 3, "Zivs", "/img/fishes.jpg" }
                });

            migrationBuilder.InsertData(
                table: "Sources",
                columns: new[] { "Id", "AnimalId", "Title", "Url" },
                values: new object[,]
                {
                    { 1, 1, "Wikipedia par suni", null },
                    { 2, 2, "Wikipedia par kaķi", null },
                    { 3, 3, "Wikipedia par zivīm", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Animals_SpeciesId",
                table: "Animals",
                column: "SpeciesId");

            migrationBuilder.CreateIndex(
                name: "IX_Facts_AnimalId",
                table: "Facts",
                column: "AnimalId");

            migrationBuilder.CreateIndex(
                name: "IX_Images_AnimalId",
                table: "Images",
                column: "AnimalId");

            migrationBuilder.CreateIndex(
                name: "IX_Sources_AnimalId",
                table: "Sources",
                column: "AnimalId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Facts");

            migrationBuilder.DropTable(
                name: "Images");

            migrationBuilder.DropTable(
                name: "Sources");

            migrationBuilder.DropTable(
                name: "Animals");

            migrationBuilder.DropTable(
                name: "Species");
        }
    }
}
