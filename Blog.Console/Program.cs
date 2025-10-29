using Blog.Infrastructure.Seed;
using Blog.Infrastructure.Persistence;

Console.WriteLine("try to seed");
Console.WriteLine("Seeding started.....");
await SeedData.SeedDb(new BlogDbContext());
Console.WriteLine("seeding succeeded");
