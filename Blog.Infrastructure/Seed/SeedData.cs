using Blog.Domain.Entities;
using Blog.Domain.ValueObject;
using Blog.Infrastructure.Persistence;
using Bogus;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Infrastructure.Seed
{
    public static class SeedData
    {
        const int sentencelimit = 5, wordslimit = 10;
        public static async Task SeedDb(BlogDbContext context, CancellationToken ct = default)
        {
            var faker = new Faker("en");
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
        }
    }
}
