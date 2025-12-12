using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BookedAndBusy.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Authors",
                columns: table => new
                {
                    AuthorId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FirstName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Age = table.Column<int>(type: "INTEGER", nullable: true),
                    Nationality = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Authors", x => x.AuthorId);
                });

            migrationBuilder.CreateTable(
                name: "Titles",
                columns: table => new
                {
                    TitleId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    BookName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    PublicationDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    PageCount = table.Column<int>(type: "INTEGER", nullable: false),
                    ISBN = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    ReadingStatus = table.Column<int>(type: "INTEGER", nullable: false),
                    Rating = table.Column<int>(type: "INTEGER", nullable: true),
                    Review = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    CompletionDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    AuthorId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Titles", x => x.TitleId);
                    table.ForeignKey(
                        name: "FK_Titles_Authors_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Authors",
                        principalColumn: "AuthorId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Authors",
                columns: new[] { "AuthorId", "Age", "FirstName", "LastName", "Nationality" },
                values: new object[,]
                {
                    { 1, 30, "Natalie", "Sue", "Canadian" },
                    { 2, 45, "Jason", "Rekulak", "American" },
                    { 3, 40, "Jessamine", "Chan", "American" },
                    { 4, 46, "Kevin", "Wilson", "American" },
                    { 5, 32, "Jenette", "McCurdy", "American" },
                    { 6, 61, "Junji", "Ito", "Japanese" },
                    { 7, 51, "Stephenie", "Meyer", "American" },
                    { 8, 80, "Anne", "Rice", "American" },
                    { 9, 81, "Charlotte Perkins", "Gilman", "American" },
                    { 10, 60, "Bret", "Easton Ellis", "American" },
                    { 11, 40, "Jessica", "Knoll", "American" },
                    { 12, 33, "Sally", "Rooney", "Irish" },
                    { 13, 79, "Jacqueline", "Harpman", "Belgian" },
                    { 14, 40, "Franz", "Kafka", "Austro-Hungarian" },
                    { 15, 43, "Otessa", "Moshfegh", "American" },
                    { 16, 45, "Agustina", "Bazterrica", "Argentinian" },
                    { 17, 53, "Toshikazu", "Kawaguchi", "Japanese" }
                });

            migrationBuilder.InsertData(
                table: "Titles",
                columns: new[] { "TitleId", "AuthorId", "BookName", "CompletionDate", "ISBN", "PageCount", "PublicationDate", "Rating", "ReadingStatus", "Review" },
                values: new object[,]
                {
                    { 1, 1, "I Hope This Finds You Well", new DateTime(2024, 7, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "9780063320376", 352, new DateTime(2024, 5, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 2, "Smart, messy, and addicting—perfect if you love unhinged office drama and oversharing." },
                    { 2, 2, "Hidden Pictures", null, "9781250819352", 300, new DateTime(2022, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 0, null },
                    { 3, 3, "The School for Good Mothers", null, "9781982156138", 336, new DateTime(2022, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, null },
                    { 4, 4, "Nothing to See Here", new DateTime(2020, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "9780062913487", 288, new DateTime(2019, 10, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 2, "Tender, weird, and hilarious—with fire children somehow being the least chaotic part." },
                    { 5, 5, "I'm Glad My Mom Died", new DateTime(2022, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "9781982185824", 320, new DateTime(2022, 8, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 2, "A heartbreaking yet inspiring memoir about the complexities of mother-daughter relationships." },
                    { 6, 6, "Dissolving Classroom", new DateTime(2024, 8, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "9781942993858", 178, new DateTime(2016, 10, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 2, "Peak Junji Ito chaos—apocalyptic guilt, melting people, and zero emotional stability." },
                    { 7, 6, "Tomie", new DateTime(2024, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "9781421590561", 752, new DateTime(2016, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 2, "Eternal evil girlfriend who refuses to stay dead—10/10 toxic icon." },
                    { 8, 6, "Tombs: Junji Ito Story Collection", null, "9781974736041", 344, new DateTime(2023, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 0, null },
                    { 9, 6, "The Liminal Zone", null, "9781974726448", 207, new DateTime(2022, 7, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 0, null },
                    { 10, 6, "Uzumaki", new DateTime(2024, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "9781421561325", 648, new DateTime(2013, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 2, "Spiral-based cosmic horror that just keeps escalating into stranger and stranger nightmares." },
                    { 11, 7, "Twilight", new DateTime(2024, 6, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "9780316160179", 544, new DateTime(2005, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 2, "A guilty pleasure vampire romance that defined a generation." },
                    { 12, 7, "New Moon", new DateTime(2024, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "9780316160193", 464, new DateTime(2006, 9, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 2, "Sad girl semester + werewolves. Painful in a very specific teenage way." },
                    { 13, 7, "Eclipse", new DateTime(2024, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "9780316160209", 528, new DateTime(2007, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 2, "Love triangle chaos, vampire politics, and a surprisingly fun big battle." },
                    { 14, 7, "Breaking Dawn", new DateTime(2024, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "9780316067928", 768, new DateTime(2008, 8, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 2, "Unhinged plot decisions back-to-back. You can’t defend it but you also can’t look away." },
                    { 15, 7, "Midnight Sun", null, "9780316707046", 672, new DateTime(2020, 8, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 0, null },
                    { 16, 8, "Interview with the Vampire", new DateTime(2024, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "9780345337665", 368, new DateTime(1976, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 2, "Gothic, dramatic, and full of petty immortal men—exactly the vampire vibes you want." },
                    { 17, 9, "The Yellow Wall-Paper", new DateTime(2024, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "9798880923137", 38, new DateTime(1892, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 2, "Short and claustrophobic—instant descent-into-madness classic." },
                    { 18, 10, "American Psycho", null, "9780679735779", 399, new DateTime(1991, 3, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 0, null },
                    { 19, 11, "Bright Young Women", null, "9781501153235", 400, new DateTime(2023, 9, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "Victim-focused true-crime-adjacent thriller that actually centers the women." },
                    { 20, 12, "Normal People", new DateTime(2024, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "9781984822185", 304, new DateTime(2020, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 2, "Emotionally damaging in a quiet way. Two people who need therapy instead of each other." },
                    { 21, 13, "I Who Have Never Known Men", new DateTime(2024, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "9781945492600", 173, new DateTime(1995, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 2, "Bleak, eerie, and haunting—like being dropped into a nightmare you slowly get used to." },
                    { 22, 14, "The Metamorphosis", new DateTime(2024, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "9781557427663", 96, new DateTime(1915, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 2, "Sad bug man classic. Short, weird, and surprisingly relatable in a capitalist hellscape." },
                    { 23, 15, "Lapvona", null, "9780593300268", 320, new DateTime(2022, 6, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 0, null },
                    { 24, 16, "Tender Is the Flesh", new DateTime(2024, 10, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "9781782275572", 224, new DateTime(2017, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 2, "So disturbing you have to pause, then keep reading anyway. Cannibalism as capitalism metaphor." },
                    { 25, 17, "Before the Coffee Gets Cold", new DateTime(2024, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "9781335430991", 272, new DateTime(2015, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 2, "Soft time-travel feelings in a tiny café. Cozy but also quietly devastating." }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Titles_AuthorId",
                table: "Titles",
                column: "AuthorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Titles");

            migrationBuilder.DropTable(
                name: "Authors");
        }
    }
}
