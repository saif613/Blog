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
            if (!await context.Users.AnyAsync(ct))
            {
                List<User> users = new();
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
            if (!await context.Posts.AnyAsync(ct))
            {
                var random = new Random();
                List<Post> posts = new();
                var users = context.Users.AsNoTracking().ToList();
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
            if (!await context.Comments.AnyAsync(ct))
            {
                var random = new Random();
                List<Comment> comments = new();

                var users = context.Users.AsNoTracking().ToList();
                var posts = context.Posts.AsNoTracking().ToList();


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
                List<Reaction> reactionsOnPosts = new();
                List<Reaction> reactionsOnComments = new();

                HashSet<string> reactionKeys = new();

                var users = context.Users.AsNoTracking().ToList();
                var posts = context.Posts.AsNoTracking().ToList();
                var comments = context.Comments.AsNoTracking().ToList();

                var reactions = Enum.GetValues(typeof(ReactionKind))
                                    .Cast<ReactionKind>();

                for (int i = 0; i < 1000; i++)
                {
                    var author = faker.PickRandom(users);
                    var post = faker.PickRandom(posts);
                    var kind = faker.PickRandom(reactions);

                    var key = $"P-{post.Id}-{author.Id}-{kind}";
                    if (reactionKeys.Add(key))
                    {
                        reactionsOnPosts.Add(new Reaction
                        {
                            PostId = post.Id,
                            UserId = author.Id,
                            Kind = kind
                        });
                    }
                }

                for (int i = 0; i < 500; i++)
                {
                    var author = faker.PickRandom(users);
                    var comment = faker.PickRandom(comments);
                    var kind = faker.PickRandom(reactions);

                    var key = $"C-{comment.Id}-{author.Id}-{kind}";
                    if (reactionKeys.Add(key))
                    {
                        reactionsOnComments.Add(new Reaction
                        {
                            CommentId = comment.Id,
                            UserId = author.Id,
                            Kind = kind
                        });
                    }
                }

                await context.Reactions.AddRangeAsync(reactionsOnPosts, ct);
                await context.Reactions.AddRangeAsync(reactionsOnComments, ct);
                await context.SaveChangesAsync(ct);
            }
            #endregion

            #region Follow
            if (!await context.Follows.AnyAsync(ct))
            {
                List<Follow> follows = new();
                HashSet<string> followKeys = new();

                var users = context.Users.AsNoTracking().ToList();

                for (int i = 0; i < 40; i++)
                {
                    var userFollower = faker.PickRandom(users);
                    var userFollowee = faker.PickRandom(users);


                    if (userFollower.Id == userFollowee.Id)
                        continue;


                    var key = $"F-{userFollower.Id}-{userFollowee.Id}";

                    if (followKeys.Add(key))
                    {
                        follows.Add(new Follow
                        {
                            FollowerId = userFollower.Id,
                            FolloweeId = userFollowee.Id
                        });
                    }
                }

                await context.Follows.AddRangeAsync(follows, ct);
                await context.SaveChangesAsync(ct);
            }

            #endregion
        }

    }
}

