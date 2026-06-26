using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp18.Domain
{
        public class Address
        {
            [Required]
            [MaxLength(200)]
            public string Street { get; set; } = null!;

            [Required]
            [MaxLength(100)]
            public string City { get; set; } = null!;

            [Required]
            [MaxLength(100)]
            public string Country { get; set; } = null!;

            [Required]
            [MaxLength(20)]
            public string PostalCode { get; set; } = null!;
        }

        [Table("Attendees")]
        public class Attendee
        {
            [Key]
            public int Id { get; set; }

            [Required]
            [MaxLength(150)]
            public string FullName { get; set; } = null!;

            [Required]
            [EmailAddress]
            [MaxLength(150)]
            public string Email { get; set; } = null!;

    
            public Address HomeAddress { get; set; } = null!;

            public virtual Badge? Badge { get; set; }
            public virtual ICollection<EventRegistration> Registrations { get; set; } = new List<EventRegistration>();
        }

        [Table("Badges")]
        public class Badge
        {
            [Key]
            public int Id { get; set; }

            [Required]
            [MaxLength(50)]
            public string BadgeNumber { get; set; } = null!;

            [Required]
            public DateTime IssuedDate { get; set; }

            [Required]
            [MaxLength(20)]
            public string Tier { get; set; } = null!;

            [Required]
            public int AttendeeId { get; set; }

            [ForeignKey(nameof(AttendeeId))]
            public virtual Attendee Attendee { get; set; } = null!;
        }
    }

