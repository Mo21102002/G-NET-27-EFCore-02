using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_27_EFCore_02.Models
{
    public class Organizer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string CompanyName { get; set; }
        public bool IsVerified { get; set; }

        public Profile Profile { get; set; }
        public List<Event> Events { get; set; }
    }
}
