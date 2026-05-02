using CuaHangQuanAo.Data;
using CuaHangQuanAo.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CuaHangQuanAo.API.Controllers
{
    [Route("api/admin/products")]
    [ApiController]
    [Authorize(Roles = "Admin")] // Chặn truy cập, chỉ Admin mới được dùng
    public class AdminProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdminProductsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/admin/products (Lấy danh sách sản phẩm cho Admin Dashboard)
        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _context.Products.ToListAsync();
            return Ok(products);
        }

        // POST: api/admin/products (Thêm sản phẩm mới)
        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] Product product)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Thêm sản phẩm thành công", productId = product.Id });
        }

        // PUT: api/admin/products/{id} (Cập nhật thông tin sản phẩm)
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] Product updateData)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound(new { message = "Không tìm thấy sản phẩm" });

            // Cập nhật các trường dữ liệu theo Schema của Huy
            product.Name = updateData.Name;
            product.Price = updateData.Price;
            product.CategoryId = updateData.CategoryId;
            product.ImageUrl = updateData.ImageUrl;
            product.Description = updateData.Description;
            product.StockQuantity = updateData.StockQuantity;

            await _context.SaveChangesAsync();
            return Ok(new { message = $"Đã cập nhật thành công sản phẩm mã {id}" });
        }

        // DELETE: api/admin/products/{id} (Xóa sản phẩm)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound(new { message = "Không tìm thấy sản phẩm" });

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return Ok(new { message = $"Đã xóa sản phẩm mã {id}" });
        }
    }
}