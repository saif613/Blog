using Blog.Appliction.DTOs;
using Blog.Domain.Entities;
using Blog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Appliction.Services
{
    public class CommentService(BlogDbContext _context)
    {
        public async Task<int> CreateCommentAsync(CreateCommentDto newComment, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(newComment.Content))
                throw new ArgumentException("Content cannot be empty", nameof(newComment.Content));

            var userExists = await _context.Users.AnyAsync(u => u.Id == newComment.UserId, ct);
            var postExists = await _context.Posts.AnyAsync(p => p.Id == newComment.PostId, ct);

            if (!userExists)
                throw new InvalidOperationException("User not found");

            if (!postExists)
                throw new InvalidOperationException("Post not found");

            var comment = new Comment
            {
                UserId = newComment.UserId,
                PostId = newComment.PostId,
                Content = newComment.Content.Trim(),
            };

            await _context.Comments.AddAsync(comment, ct);
            await _context.SaveChangesAsync(ct);
            return comment.Id;
        }
        public async Task SoftDeleteCommentAsync(int commentId, CancellationToken ct = default)
        {
            var comment = await _context.Comments.FindAsync(commentId, ct);
            if (comment is null || comment.IsDeleted)
                return;

            comment.IsDeleted = true;
            await _context.SaveChangesAsync(ct);
        }
        public async Task UpdateCommentAsync(int commentId, int currentUserId, UpdateCommentDto dto, CancellationToken ct = default)
        {
            // get the comment with its post
            var comment = await _context.Comments
                .Include(c => c.Post)
                .FirstOrDefaultAsync(c => c.Id == commentId);

            if (comment is null)
                throw new Exception("Comment not found");

            if (string.IsNullOrWhiteSpace(dto.Content))
                throw new Exception("Content cannot be empty");

            // check if the current user is the owner of the comment that he wants to edit
            if (comment.UserId != currentUserId)
                throw new Exception("You are not allowed to edit this comment");

            // check if the post for this comment exists
            if (comment.Post is null)
                throw new Exception("The post for this comment does not exist");

            comment.Content = dto.Content.Trim();

            await _context.SaveChangesAsync(ct);
        }
        public async Task<IReadOnlyList<FeedItemComment>> GetHomeFeedAsync(int userId, int pageNumber = 1, int pageSize = 10, CancellationToken ct = default)
        {
            if (pageNumber <= 0) pageNumber = 1;

            if (pageSize <= 0) pageSize = 10;

            var skip = (pageNumber - 1) * pageSize;

            var comments = _context.Comments
                .AsNoTracking()
                .Where(c => !c.IsDeleted)
                .OrderByDescending(c => c.CreatedAt)
                .Skip(skip)
                .Take(pageSize)
                .Select(c => new FeedItemComment
                {
                    CommentId = c.Id,
                    Author = c.User!.UserName ?? string.Empty,
                    Content = c.Content ?? string.Empty,
                    LikeCount = c.Reactions.Count(),
                    YouLiked = c.Reactions.Any(r => r.UserId == userId)
                });

            return await comments.ToListAsync(ct);
        }
    }
}
