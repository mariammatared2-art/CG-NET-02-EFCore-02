using static System.Runtime.InteropServices.JavaScript.JSType;
using ConsoleApp18.Data;
using ConsoleApp18.Domain;
namespace ConsoleApp18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Assignment
            //Console.WriteLine("--- Organizing EventHub Database ---");

            //using (var context = new EventHubDbContext())
            //{
               
            //    context.Database.EnsureDeleted();
            //    context.Database.EnsureCreated();
            //    Console.WriteLine("Database Successfully Synced.");

              
            //    var organizer = new Organizer { Name = "Tech Corp Inc.", IsVerified = true };
            //    var profile = new Profile { Bio = "Leading developer conference host.", Organizer = organizer };

            //    var mainEvent = new Event
            //    {
            //        Title = "Global Tech Summit 2026",
            //        Description = "Annual developer gather up",
            //        StartDate = DateTime.Now.AddDays(30),
            //        MaxAttendees = 500,
            //        Organizer = organizer
            //    };

            //    var subSession = new Event
            //    {
            //        Title = "EF Core Deep Dive Breakout",
            //        Description = "Advanced modeling session",
            //        StartDate = DateTime.Now.AddDays(30).AddHours(2),
            //        MaxAttendees = 50,
            //        Organizer = organizer,
            //        ParentEvent = mainEvent
            //    };

            //    context.Organizers.Add(organizer);
            //    context.Profiles.Add(profile);
            //    context.Events.AddRange(mainEvent, subSession);

            //    context.SaveChanges();
            //    Console.WriteLine("Data pipeline seeding completed seamlessly!");
                #endregion
            }
        }
    }
}
