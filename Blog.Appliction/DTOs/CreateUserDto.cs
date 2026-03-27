using Blog.Domain.ValueObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Appliction.DTOs
{
    public record CreateUserDto
    {
        public required string UserName { get; init; }
        public required string Email { get; init; }
        public string? Bio { get; set; }
    }
}
