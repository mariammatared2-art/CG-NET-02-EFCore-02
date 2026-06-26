using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp18.Domain
{
    internal class Organizer
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? CompanyName { get; set; }
        public bool IsVerified { get; set; }

        
        public Profile Profile { get; set; } = null!;
        public ICollection<Event> Events { get; set; } = new List<Event>();
    }

    public class Profile
    {
        public int Id { get; set; }
        public string Bio { get; set; } = null!;
        public string? WebsiteUrl { get; set; }
        public string? LogoUrl { get; set; }

        public int OrganizerId { get; set; }
        public Organizer Organizer { get; set; } = null!;
    }

    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int MaxAttendees { get; set; }

     
        public int? ParentEventId { get; set; }
        public Event? ParentEvent { get; set; }
        public ICollection<Event> SubSessions { get; set; } = new List<Event>();

      
        public int OrganizerId { get; set; }
        public Organizer Organizer { get; set; } = null!;
        public ICollection<EventRegistration> Registrations { get; set; } = new List<EventRegistration>();
    }

   
    public class EventRegistration
    {
        public int EventId { get; set; }
        public Event Event { get; set; } = null!;

        public int AttendeeId { get; set; }
        public Attendee Attendee { get; set; } = null!;

        public string? Note { get; set; }
        public DateTime RegistrationDate { get; set; }
    }
}

