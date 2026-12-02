using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.Models
{
    public class ViTien
    {
        [Key]
        [StringLength(5, MinimumLength = 5)]
        public string MaVi { get; set; } = "";

        [Required]
        public string UserId { get; set; } = "";

        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; }

        [Column(TypeName = "numeric(18,2)")]
        public decimal SoDu { get; set; } = 0;

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        public ICollection<GiaoDichVi> GiaoDichVis { get; set; } = new List<GiaoDichVi>();
    }
}