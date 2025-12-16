using System;
using System.Collections.Generic;

namespace KursAPI.Models
{

    public partial class KatalogItem
    {
        public int IdItema { get; set; }

        public string Warehouse { get; set; } = null!;

        public int Year { get; set; }

        public string Publisher { get; set; } = null!;

        public string Title { get; set; } = null!;

        public string Genre { get; set; } = null!;

        public int Kolichestvo { get; set; }

        public virtual ICollection<VidachaItem> VidachaItems { get; set; } = new List<VidachaItem>();
    }
}
