using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Appliction.DTOs
{
    public class FeedItemComment
    {
        public int CommentId { get; set; }
        public string Author { get; set; } = null!;
        public string Content { get; set; } = null!;
        public int LikeCount { get; set; }
        public bool YouLiked { get; set; }
    }
}
