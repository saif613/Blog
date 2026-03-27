using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Appliction.DTOs
{
    public class FollowDto
    {
        public required int FollowerId { get; init; }
        public required int FolloweeId { get; init; }
    }
}
