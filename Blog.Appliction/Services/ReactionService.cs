using Blog.Domain.Entities;
using Blog.Domain.Enums;
using Blog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Appliction.Services
{
    public class ReactionService(BlogDbContext _context)
    {
        public async Task PutReactionAsyncOnPost(int userId, int postId, ReactionKind kind, CancellationToken ct = default)
        {
            var userExists = await _context.Users.AnyAsync(u => u.Id == userId, ct);
            var postExists = await _context.Posts.AnyAsync(p => p.Id == postId, ct);
            if (!userExists)
                throw new InvalidOperationException("User not found");
            if (!postExists)
                throw new InvalidOperationException("Post not found");

            var reaction = await _context.Reactions
                .FirstOrDefaultAsync(r => r.UserId == userId && r.PostId == postId, ct);

            if (reaction is null)
            {
                _context.Reactions.Add(new Reaction
                {
                    UserId = userId,
                    PostId = postId,
                    Kind = kind

                });
            }

            else if (reaction.Kind != kind)
            {
                reaction.Kind = kind;
                
            }
            await _context.SaveChangesAsync(ct);
        }
    }
}
