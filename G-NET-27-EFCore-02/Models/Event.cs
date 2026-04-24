using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_27_EFCore_02.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int MaxAttendees { get; set; }
        public string Description { get; set; }
        public int OrganizerId { get; set; }
        public int? ParentEventId { get; set; }
        public Organizer Organizer { get; set; }
        
        

        public Event? ParentEvent { get; set; }

        // 🔗 Children (Sessions)
        public ICollection<Event> Sessions { get; set; } = new List<Event>();

        public ICollection<Registration> Registrations { get; set; }
    }
}
