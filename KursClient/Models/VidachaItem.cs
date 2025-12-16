
namespace KursClient.Models
{
    public partial class VidachaItem
    {
        public int Id { get; set; }
        public int EditionId { get; set; }
        public DateOnly DataVidachi { get; set; }
        public DateOnly DataVozvrata { get; set; }
        public int IdItem { get; set; }
    }
}
