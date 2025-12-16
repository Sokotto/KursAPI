using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KursClient.Models
{
    public partial class Warehouse
    {
        public int IdWarehouse { get; set; }

        public string? Surname { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? Address { get; set; }

        public string? Phone { get; set; }

        public string? AdditionalInformation { get; set; }

        public virtual ICollection<Edition> Editions { get; set; } = new List<Edition>();
    }
}
