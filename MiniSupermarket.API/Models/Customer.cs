
namespace MiniSupermarket.API.Models
{
    // Lớp biểu diễn thực thể Khách hàng thân thiết
    public class Customer
    {
        // Mã định danh khách hàng
        public int CustomerId { get; set; }

        // Họ và tên khách hàng
        public string CustomerName { get; set; } = string.Empty;

        // Số điện thoại liên hệ
        public string PhoneNumber { get; set; } = string.Empty;

        // Địa chỉ khách hàng
        public string? Address { get; set; }

        // Điểm tích lũy
        public int RewardPoints { get; set; } = 0;

        // Hạng thành viên
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
