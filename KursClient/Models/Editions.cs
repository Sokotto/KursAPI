using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KursClient.Models
{
    public partial class Edition
    {
        public int IdEdition { get; set; }

        public int IdWarehouse { get; set; }

        public string EditionName { get; set; } = null!;

        public int Volume { get; set; }

        public int Circulation { get; set; }

        public virtual Warehouse IdWarehouseNavigation { get; set; } = null!;

        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
        public object EditionId { get; internal set; }
    }
}
