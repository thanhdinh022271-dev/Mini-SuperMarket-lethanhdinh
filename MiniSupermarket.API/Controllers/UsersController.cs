using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.Security.Claims;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private static readonly HashSet<string> ValidRoles = new(StringComparer.OrdinalIgnoreCase)
        {
            "Admin",
            "Cashier",
            "Warehouse"
        };

        private readonly SupermarketDbContext _context;

        public UsersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. GET: Lấy danh sách tài khoản nhân viên (Chỉ Admin)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _context.Users
                .AsNoTracking()
                .OrderBy(u => u.UserId)
                .Select(u => new
                {
                    Id = u.UserId,
                    u.UserId,
                    u.Username,
                    u.FullName,
                    u.Role,
                    u.IsActive
                })
                .ToListAsync();

            return Ok(users);
        }

        // 2. POST: Tạo mới tài khoản nhân viên (Chỉ Admin)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
            {
                return BadRequest(new { message = "Tên đăng nhập và mật khẩu không được để trống!" });
            }

            string username = dto.Username.Trim();
            bool exists = await _context.Users.AnyAsync(u => u.Username == username);
            if (exists)
            {
                return Conflict(new { message = $"Tên đăng nhập '{username}' đã tồn tại!" });
            }

            string role = string.IsNullOrWhiteSpace(dto.Role) ? "Cashier" : dto.Role.Trim();
            if (!ValidRoles.Contains(role))
            {
                return BadRequest(new { message = "Vai trò không hợp lệ! Chỉ chấp nhận: Admin, Cashier, Warehouse." });
            }

            // Chuẩn hóa chữ hoa/thường tên vai trò
            role = role.Equals("Admin", StringComparison.OrdinalIgnoreCase) ? "Admin"
                 : role.Equals("Warehouse", StringComparison.OrdinalIgnoreCase) ? "Warehouse"
                 : "Cashier";

            var user = new User
            {
                Username = username,
                PasswordHash = dto.Password.Trim(),
                FullName = string.IsNullOrWhiteSpace(dto.FullName) ? username : dto.FullName.Trim(),
                Role = role,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new
            {
                Id = user.UserId,
                user.UserId,
                user.Username,
                user.FullName,
                user.Role,
                user.IsActive
            });
        }

        // 3. PUT: Đặt lại mật khẩu về mặc định (123456)
        [HttpPut("{id:int}/reset-password")]
        public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordDto? dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản!" });
            }

            string newPassword = string.IsNullOrWhiteSpace(dto?.NewPassword) ? "123456" : dto.NewPassword.Trim();
            user.PasswordHash = newPassword;
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Đã đặt lại mật khẩu cho tài khoản '{user.Username}' thành '{newPassword}'." });
        }

        // 4. PUT: Khóa / Mở khóa tài khoản
        [HttpPut("{id:int}/toggle-active")]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản!" });
            }

            string? currentUsername = User.FindFirstValue(ClaimTypes.Name);
            if (!string.IsNullOrWhiteSpace(currentUsername) &&
                user.Username.Equals(currentUsername, StringComparison.OrdinalIgnoreCase) &&
                user.IsActive)
            {
                return BadRequest(new { message = "Không thể tự khóa tài khoản đang đăng nhập!" });
            }

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                user.UserId,
                user.Username,
                user.IsActive,
                message = user.IsActive
                    ? $"Đã mở khóa tài khoản '{user.Username}'."
                    : $"Đã khóa tài khoản '{user.Username}'."
            });
        }
    }

    public class CreateUserDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "Cashier";
    }

    public class ResetPasswordDto
    {
        public string? NewPassword { get; set; }
    }
}
