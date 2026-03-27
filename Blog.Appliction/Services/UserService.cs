using Blog.Appliction.DTOs;
using Blog.Domain.Entities;
using Blog.Domain.ValueObject;
using Blog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Appliction.Services
{
    public class UserService(BlogDbContext _context)
    {
        public async Task<int> CreateUserAsync(CreateUserDto userDto, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(userDto.UserName) || userDto.Email is null)
                throw new ArgumentException("user data can`t be empty");

            var normalizedusername = userDto.UserName.Trim().ToLowerInvariant();

            if (await _context.Users.AnyAsync(u => u.UserName == normalizedusername, ct))
                throw new ArgumentException($"username {normalizedusername} is already taken");

            var user = new User
            {
                UserName = normalizedusername,
                Email = Email.Create(userDto.Email),
                Bio = userDto.Bio?.Trim(),
            };
            await _context.Users.AddAsync(user, ct);
            await _context.SaveChangesAsync(ct);
            return user.Id;
        }

        public async Task<User?> GetUserByIdAsync(int userId, CancellationToken ct = default)
        {
            if (userId <= 0)
                throw new ArgumentException("invalid user id");
            if (!await _context.Users.AnyAsync(u => u.Id == userId, ct))
                throw new KeyNotFoundException($"user with id {userId} not found");

            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId, ct);
        }

        //public async Task FollowAsync(FollowDto follow, CancellationToken ct = default)
        //{

        //}
    }
}
