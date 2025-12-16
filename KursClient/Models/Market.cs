using System;
using System.Collections.Generic;
using System.Windows.Controls;

namespace KursClient.Models
{

    public partial class Market
    {
        public int IdMarket { get; set; }
        public string СompanyName { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
