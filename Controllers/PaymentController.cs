using CuaHangQuanAo.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CuaHangQuanAo.API.Controllers
{
    [Route("api/payments")]
    [ApiController]
    [Authorize] // Bắt buộc đăng nhập để đảm bảo an toàn giao dịch
    public class PaymentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PaymentController(AppDbContext context)
        {
            _context = context;
        }

        private int GetUserId()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.Parse(userIdClaim ?? "0");
        }

        // POST: api/payments/{orderId}
        [HttpPost("{orderId}")]
        public async Task<IActionResult> ProcessPayment(int orderId, [FromQuery] string paymentMethod = "COD")
        {
            var userId = GetUserId();

            // 1. Tìm đơn hàng trong DB và kiểm tra xem có đúng là của user đang đăng nhập không
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

            if (order == null)
            {
                return NotFound(new { message = "Không tìm thấy đơn hàng của bạn!" });
            }

            // 2. Kiểm tra trạng thái: Chỉ thanh toán những đơn đang "Pending"
            if (order.Status != "Pending")
            {
                return BadRequest(new { message = "Đơn hàng này đã được thanh toán hoặc đang xử lý!" });
            }

            // 3. Xử lý logic theo phương thức thanh toán
            if (paymentMethod.ToUpper() == "COD")
            {
                // Thanh toán khi nhận hàng
                order.Status = "Processing"; // Chuyển sang trạng thái Đang chuẩn bị hàng
            }
            else if (paymentMethod.ToUpper() == "VNPAY" || paymentMethod.ToUpper() == "MOMO")
            {
                // Tạm thời giả lập giao dịch online thành công
                // Chỗ này sau này Lộc sẽ gọi API của VNPay/Momo để lấy URL thanh toán
                order.Status = "Paid"; // Đã thanh toán
            }
            else
            {
                return BadRequest(new { message = "Phương thức thanh toán không được hỗ trợ!" });
            }

            // 4. Lưu cập nhật vào Database
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = $"Cập nhật thanh toán thành công bằng phương thức {paymentMethod.ToUpper()}!",
                orderId = order.Id,
                totalAmount = order.TotalAmount,
                newStatus = order.Status
            });
        }
    }
}