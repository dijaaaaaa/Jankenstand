using FimlsActorsEF.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace FimlsActorsEF
{
    internal class Program
    {
        //DATA BASE FIRST OPTION:
        //bitte bei NuGEt installieren:
        //EntityFrameworkCore.SqlServer
        //EntityFrameworkCore.Tools
        //das eingeben bei NuGet Package Manager Console:
        //scaffold-dbcontext -provider Microsoft.EntityFrameworkCore.Sqlserver - connection "Server=(localDb)\MSSQLLocalDb;Database=Actors;Trusted_Connection=True" - OutputDir Models

        //CODE FIRST OPTION:
        //das eingeben bei NuGet Package Manager Console:
        // add-migration Initialmigration | Initialmigration ist der Name der Migration kannst du frei wählen muss nicht so heißen 
        // damit haben wir eine anleitung gegeben wie die Datenbank aussehen soll 
        // update-database | es updatet die Datenbank mit der Anleitung die wir gegeben haben

        //(Wichtigsten)ATRIBUTE:
        //[key]
        //die Spalte ist der Primärschlüssel
        //[reqierd]
        //die Spalte darf nicht null sein
        //[StringLenght(50)]
        //die länge der Spalte in der Datenbank
        //[Column(NameINDb)]
        //NameINDb ist der Name der Spalte in der Datenbank
        //[NotMapped]
        //soll nicht in der Datenbank gespeichert werden
        //[Table]
        //NameINDb ist der Name der Tabelle in der Datenbank

        static void Main(string[] args)
        {
            //sachen ausgeben die in der Datenbank gespeichert sind dieser fall alle schauspiler 
            ActorsContext context = new ActorsContext();
            context.Actors.ToList().ForEach(a => Console.WriteLine(a.FirstName));

            //Neuen Film anlegen 
            Movie NewMovie = new();
            NewMovie.MovieTitle = "Jumanji";

            context.Movies.Add(NewMovie);
            context.SaveChanges(); //Änderung in die Datenbank speichern 

            //komplexere Abfragen mit LINQ

        }
    }
}
