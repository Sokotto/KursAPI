using System;
using System.Collections.Generic;

namespace KursAPI.Models
{

    public partial class AbonimentnieKartochki
    {
        public int EditionId { get; set; }
        public DateOnly DataAbonimenta { get; set; }
        public DateOnly? DataVozvrataAbonimenta { get; set; }
        public virtual Editions Edition { get; set; } = null!;
    }
}
