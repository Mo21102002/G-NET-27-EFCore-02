using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_27_EFCore_02.Models
{
    public class Attendee
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public ICollection<Registration> Registrations { get; set; }
        public Badge Badge { get; set; }
        public Address Address { get; set; }
    }
}
