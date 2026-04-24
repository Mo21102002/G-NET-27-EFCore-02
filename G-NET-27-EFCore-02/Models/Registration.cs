using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_27_EFCore_02.Models
{
    public class Registration
    {
        [ForeignKey("Attendee")]
        public int AttendeeId { get; set; }
        [ForeignKey("Event")]
        public int EventId { get; set; }

        public DateTime RegistrationDate { get; set; }
        public string? Note { get; set; }

        public Attendee Attendee { get; set; }
        public Event Event { get; set; }
    }
}
