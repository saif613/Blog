using Blog.Domain.Entities;
using Blog.Domain.Enums;
using Blog.Domain.ValueObject;
using Blog.Infrastructure.Persistence;
using Bogus;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Blog.Infrastructure.Seed
{
    public class SeedData
    {
        const int sentencelimit = 5, wordslimit = 10;
        public static async Task SeedDb(BlogDbContext context, CancellationToken ct = default)
        {
            var faker = new Faker();
            #region Seed Users
            var users = new List<User>();

            if (!await context.Users.AnyAsync(ct))
            {
                for (int i = 0; i < 10; i++)
                {
                    var username = faker.Internet.UserName().ToLowerInvariant();
                    var email = Email.Create($"{username}@example.com");
                    users.Add(new User
                    {
                        UserName = username,
                        Email = email,
                        Bio = faker.Lorem.Sentence(wordslimit)
                    });
                }
                await context.Users.AddRangeAsync(users, ct);
                await context.SaveChangesAsync(ct);
            }
            #endregion

            #region Seed Posts
            var posts = new List<Post>();
            if (!await context.Posts.AnyAsync(ct))
            {
                var random = new Random();
                users = context.Users.AsNoTracking().ToList();
                for (int i = 0; i < 50; i++)
                {
                    var author = faker.PickRandom(users);
                    posts.Add(new Post
                    {
                        UserId = author.Id,
                        Content = faker.Lorem.Paragraph(random.Next(sentencelimit))
                    });
                }
                await context.Posts.AddRangeAsync(posts, ct);
                await context.SaveChangesAsync(ct);
            }
            #endregion

            #region Seed Comment
            var comments = new List<Comment>();
            if (!await context.Comments.AnyAsync(ct))
            {
                var random = new Random();

                users = await context.Users.AsNoTracking().ToListAsync(ct);
                posts = await context.Posts.AsNoTracking().ToListAsync(ct);
                for (int i = 0; i < 100; i++)
                {
                    var author = faker.PickRandom(users);
                    var pargraph = faker.PickRandom(posts);
                    comments.Add(new Comment
                    {
                        PostId = pargraph.Id,
                        UserId = author.Id,
                        Content = faker.Lorem.Paragraph(random.Next(sentencelimit))
                    });
                }
                await context.Comments.AddRangeAsync(comments, ct);
                await context.SaveChangesAsync(ct);
            }
            #endregion

            #region Seed Reaction
            if (!await context.Reactions.AnyAsync(ct))
            {
                var reactionKind = Enum.GetValues<ReactionKind>();
                var reactionToAdd = new List<Reaction>();
                var reactedUserPost = new HashSet<(int, int)>();
                var reactedUserComment = new HashSet<(int, int)>();
                HashSet<string> reactionKeys = new();
                var random = new Random();

                users = await context.Users.AsNoTracking().ToListAsync(ct);
                posts = await context.Posts.AsNoTracking().ToListAsync(ct);
                comments = await context.Comments.AsNoTracking().ToListAsync(ct);

                for (int i = 0; i < 1000; i++)
                {
                    var user = faker.PickRandom(users);
                    var post = faker.PickRandom(posts);
                    var comment = faker.PickRandom(comments);
                    var kind = faker.PickRandom(reactionKind);
                    bool reactToPost = random.Next(10) % 2 == 1;

                    if (reactToPost)
                    {
                        if (reactedUserPost.Add((user.Id, post.Id)))
                        {
                            reactionToAdd.Add(new Reaction
                            {
                                UserId = user.Id,
                                PostId = post.Id,
                                Kind = kind,
                            });
                        }
                    }
                    else
                    {
                        if (reactedUserComment.Add((user.Id, comment.Id)))
                        {
                            reactionToAdd.Add(new Reaction
                            {
                                UserId = user.Id,
                                CommentId = comment.Id,
                                Kind = kind,
                            });
                        }
                    }
                }
                await context.Reactions.AddRangeAsync(reactionToAdd, ct);
                await context.SaveChangesAsync(ct);
            }
            #endregion

            #region Followings
            users = await context.Users.AsNoTracking().ToListAsync(ct);
            const double density = 0.5;
            var userIds = users.Select(userId => userId.Id).ToArray();


            var allPairs =
                (from followerId in userIds
                 from followeeId in userIds
                 where followerId != followeeId
                 select new Follow
                 {
                     FollowerId = followerId,
                     FolloweeId = followeeId,
                 }).ToList();

            var taken = (int)(allPairs.Count() * density);

            var rnd = Random.Shared;
            for (int i = allPairs.ToList().Count() - 1; i >= 0; i--)
            {
                int j = rnd.Next(i + 1);
                (allPairs[i], allPairs[j]) = (allPairs[j], allPairs[i]);
            }

            var shuffled = allPairs
                .Take(taken)
                .ToList();

            await context.Follows.AddRangeAsync(shuffled, ct);
            await context.SaveChangesAsync(ct);
            #endregion
        }
    }
}