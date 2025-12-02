using Blog.Appliction.DTOs;
using Blog.Domain.Entities;
using Blog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Appliction.Services
{
    public class PostService(BlogDbContext _context)
    {
        public async Task<int> CreatePostAsync(CreatePostDto newPost, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(newPost.Content))
                throw new ArgumentException("Content cannot be empty", nameof(newPost.Content));

            var userExists = await _context.Users.AnyAsync(u => u.Id == newPost.UserId, ct);

            if (!userExists)
                throw new InvalidOperationException("Author not found");

            var post = new Post
            {
                UserId = newPost.UserId,
                Content = newPost.Content.Trim(),
            };

            await _context.Posts.AddAsync(post, ct);
            await _context.SaveChangesAsync(ct);

            return post.Id;
        }
        public async Task SoftDeletePostsync(int postId, CancellationToken ct = default)
        {
            var post = await _context.Posts.FindAsync(postId, ct);
            if (post is null || post.IsDeleted)
                return;

            post.IsDeleted = true;
            await _context.SaveChangesAsync(ct);
        }
        public async Task RestorePostAsync(int postId, CancellationToken ct = default)
        {
            var post = await _context.Posts
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(p => p.IsDeleted && p.Id == postId, ct);

            if (post is null)
                return;

            post.IsDeleted = false;
            await _context.SaveChangesAsync(ct);
        }
        public async Task<IReadOnlyList<FeedItemDto>> GetHomeFeedAsync(int userId, int pageNumber = 1, int pageSize = 10, CancellationToken ct = default)
        {
            if (pageNumber <= 0) pageNumber = 1;

            if (pageSize <= 0) pageSize = 10;

            var followees = _context.Follows
                .Where(f => f.FollowerId == userId)
                .Select(f => f.FolloweeId);

            var skip = (pageNumber - 1) * pageSize;

            var feedQuery = _context.Posts
                .AsNoTracking()
                .Where(p => followees.Contains(p.UserId!.Value))
                .OrderByDescending(p => p.CreatedAt)
                .Skip(skip)
                .Take(pageSize)
                .Select(p => new FeedItemDto
                {
                    PostId = p.Id,
                    Author = p.User!.UserName ?? string.Empty,
                    Content = p.Content ?? string.Empty,
                    LikeCount = p.Reactions.Count(),
                    CommentCount = p.Comments.Count(),
                    YouLiked = p.Reactions.Any(r => r.UserId == userId)
                });

            return await feedQuery.ToListAsync(ct);
        }
    }
}
