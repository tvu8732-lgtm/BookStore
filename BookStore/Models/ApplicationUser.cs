using Microsoft.AspNetCore.Identity;

namespace BookStore.Models
{
    public class ApplicationUser : IdentityUser
    {
        public Cart? Cart { get; set; }
        public string? DiaChiNhanHang { get; set; }
        public ViTien? ViTien { get; set; }
    }
}