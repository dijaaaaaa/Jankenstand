/*using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FimlsActorsEF.Migrations
{
    /// <inheritdoc />
    public partial class Initialmigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Actors",
                columns: table => new
                {
                    ActorID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    LastName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Actors__57B3EA2BC465B779", x => x.ActorID);
                });

            migrationBuilder.CreateTable(
                name: "Movies",
                columns: table => new
                {
                    MovieID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MovieTitle = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Movies__4BD2943A66179326", x => x.MovieID);
                });

            migrationBuilder.CreateTable(
                name: "Actors_Movies",
                columns: table => new
                {
                    ActorID = table.Column<int>(type: "int", nullable: false),
                    MovieID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Actors_M__E30EC36820D34D47", x => new { x.ActorID, x.MovieID });
                    table.ForeignKey(
                        name: "FK__Actors_Mo__Actor__3A81B327",
                        column: x => x.ActorID,
                        principalTable: "Actors",
                        principalColumn: "ActorID");
                    table.ForeignKey(
                        name: "FK__Actors_Mo__Movie__3B75D760",
                        column: x => x.MovieID,
                        principalTable: "Movies",
                        principalColumn: "MovieID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Actors_Movies_MovieID",
                table: "Actors_Movies",
                column: "MovieID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Actors_Movies");

            migrationBuilder.DropTable(
                name: "Actors");

            migrationBuilder.DropTable(
                name: "Movies");
        }
    }
}*/
//NOTIZEN 
// up und down methode sind die beiden methoden die wir brauchen um die migration zu erstellen und auch wieder rückgängig zu machen.
// so wie git commit und git push.
// DAS IST CODE FIRST OPTION: wir haben die datenbank schon und wir wollen den code erstellen.