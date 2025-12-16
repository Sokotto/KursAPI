using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Windows.Controls;

namespace KursClient.Models
{

    public partial class Customer
    {
        public int IdCustomer { get; set; }
        public string Vid { get; set; } = null!;
        public int IdPerson { get; set; }
        public string Address { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Fax { get; set; } = null!;
        public virtual Person IdPersonNavigation { get; set; } = null!;
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
