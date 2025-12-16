using System;
using System.Collections.Generic;

namespace KursAPI.Models
{

    public partial class VidachaItem
    {
        public int Id { get; set; }

        public int EditionId { get; set; }

        public DateOnly DataVidachi { get; set; }

        public DateOnly DataVozvrata { get; set; }

        public int IdItema { get; set; }

        public virtual Editions Edition { get; set; } = null!;

        public virtual KatalogItem IdItemNavigation { get; set; } = null!;
    }
}
