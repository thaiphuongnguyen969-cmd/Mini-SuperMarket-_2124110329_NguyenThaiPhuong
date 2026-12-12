using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models
{
    public class CategoryDto
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Tên nhóm hàng không được để trống.")]
        [StringLength(100, MinimumLength = 3, 
            ErrorMessage = "Tên nhóm hàng phải từ 3-100 ký tự.")]
        public string CategoryName { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Mô tả không được vượt quá 500 ký tự.")]
        public string? Description { get; set; }
    }
}
