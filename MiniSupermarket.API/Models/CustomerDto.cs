using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models
{
    public class CustomerDto
    {
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Tên khách hàng không được để trống.")]
        [StringLength(100, MinimumLength = 3,
            ErrorMessage = "Tên khách hàng phải từ 3-100 ký tự.")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Số điện thoại không được để trống.")]
        [RegularExpression(@"^(\+84|0)[0-9]{9}$",
            ErrorMessage = "Số điện thoại không hợp lệ.")]
        public string PhoneNumber { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "Địa chỉ không được vượt quá 200 ký tự.")]
        public string? Address { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Điểm thưởng không được âm.")]
        public int RewardPoints { get; set; }

        [Required(ErrorMessage = "Hạng thẻ không được để trống.")]
        [RegularExpression(@"^(Chuẩn|Bạc|Vàng|Bạch Kim)$",
            ErrorMessage = "Hạng thẻ không hợp lệ.")]
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
