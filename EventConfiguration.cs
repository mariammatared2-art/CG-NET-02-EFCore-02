using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp18.Domain;
namespace ConsoleApp18.Data.Configurations
{
    internal class EventConfiguration: IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.ToTable("Events");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Title).IsRequired().HasMaxLength(200);
            builder.Property(e => e.Description).IsRequired().HasMaxLength(2000);
            builder.Property(e => e.StartDate).IsRequired();
            builder.Property(e => e.EndDate).IsRequired(false);
            builder.Property(e => e.MaxAttendees).IsRequired();

 
            builder.Property<DateTime>("CreatedAt").IsRequired();
            builder.Property<DateTime>("LastModified").IsRequired();

            builder.HasOne(e => e.ParentEvent)
                   .WithMany(e => e.SubSessions)
                   .HasForeignKey(e => e.ParentEventId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class EventRegistrationConfiguration : IEntityTypeConfiguration<EventRegistration>
    {
        public void Configure(EntityTypeBuilder<EventRegistration> builder)
        {
            builder.ToTable("EventRegistrations");

        
            builder.HasKey(er => new { er.EventId, er.AttendeeId });

            builder.Property(er => er.Note).HasMaxLength(500).IsRequired(false);
            builder.Property(er => er.RegistrationDate).IsRequired();

        
            builder.HasOne(er => er.Event)
                   .WithMany(e => e.Registrations)
                   .HasForeignKey(er => er.EventId);

            builder.HasOne(er => er.Attendee)
                   .WithMany(a => a.Registrations)
                   .HasForeignKey(er => er.AttendeeId);
        }
    }

}

