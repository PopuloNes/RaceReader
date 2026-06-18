using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using System.Linq;
using RaceReader.Models;

namespace RaceReader.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roleNames = { "Admin", "User" };
            IdentityResult roleResult;

            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            var adminEmail = "admin@racereader.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                var user = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    TokenBalance = 1000 
                };

                var createPowerUser = await userManager.CreateAsync(user, "Admin123!");
                if (createPowerUser.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Admin");
                }
            }

            var testEmail = "test@racereader.com";
            var testUser = await userManager.FindByEmailAsync(testEmail);
            if (testUser == null)
            {
                var user = new ApplicationUser
                {
                    UserName = testEmail,
                    Email = testEmail,
                    EmailConfirmed = true,
                    TokenBalance = 0 
                };

                var createTestUser = await userManager.CreateAsync(user, "Test123!");
                if (createTestUser.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "User");
                }
            }

            var dbContext = serviceProvider.GetRequiredService<ApplicationDbContext>();
            if (!dbContext.Categories.Any())
            {
                var cat1 = new Category { Name = "Autobiography" };
                var cat2 = new Category { Name = "Magazine" };
                var cat3 = new Category { Name = "Technical / Engineering" };
                var cat4 = new Category { Name = "History" };
                
                dbContext.Categories.AddRange(cat1, cat2, cat3, cat4);
                await dbContext.SaveChangesAsync();
                
                if (!dbContext.Books.Any())
                {
                    dbContext.Books.AddRange(
                        new Book {
                            Title = "Ayrton Senna Biography",
                            Author = "Jane Doe",
                            Description = "The life of the legendary F1 driver. A deep look into his career and legacy.",
                            CategoryId = cat1.Id,
                            CoverImagePath = "/uploads/283df83c-1cd6-45b2-9b68-489c585d4692.png",
                            PdfFilePath = "/uploads/9e037279-bb44-47b1-8623-aeca4b076f83.pdf"
                        },
                        new Book {
                            Title = "F1 2024 Technical Review",
                            Author = "Giorgio Piola",
                            Description = "A deep dive into the engineering and aerodynamics of 2024 F1 cars.",
                            CategoryId = cat3.Id,
                            CoverImagePath = "/uploads/32ebea11-bce1-4d92-957a-af330785122e.png",
                            PdfFilePath = "/uploads/ac773fc4-bf28-4644-a2bd-4dc911bd542a.pdf"
                        },
                        new Book {
                            Title = "How to Build a Car",
                            Author = "Adrian Newey",
                            Description = "The autobiography of the world's greatest Formula 1 designer.",
                            CategoryId = cat1.Id,
                            CoverImagePath = "/uploads/151a8c39-df7a-4a17-8feb-4b06ac940b72.png",
                            PdfFilePath = "/uploads/c6c90745-1a24-43f0-808b-3176197b279d.pdf"
                        }
                    );
                    await dbContext.SaveChangesAsync();
                }
            }

            var testUserFromDb = await userManager.FindByEmailAsync("test@racereader.com");
            var adminUserFromDb = await userManager.FindByEmailAsync("admin@racereader.com");

            if (testUserFromDb != null && adminUserFromDb != null)
            {
                var books = dbContext.Books.ToList();
                foreach (var book in books)
                {
                    if (!dbContext.Comments.Any(c => c.BookId == book.Id))
                    {
                        dbContext.Comments.AddRange(
                            new Comment { BookId = book.Id, UserId = testUserFromDb.Id, Text = "Great book, highly recommend it! An absolute must-read for any motorsport fan.", CreatedAt = DateTime.UtcNow.AddDays(-2) },
                            new Comment { BookId = book.Id, UserId = adminUserFromDb.Id, Text = "Found it a bit technical in some chapters, but overall very interesting.", CreatedAt = DateTime.UtcNow.AddDays(-1) }
                        );
                    }

                    if (!dbContext.Ratings.Any(r => r.BookId == book.Id))
                    {
                        dbContext.Ratings.AddRange(
                            new Rating { BookId = book.Id, UserId = testUserFromDb.Id, Score = 5, CreatedAt = DateTime.UtcNow.AddDays(-2) },
                            new Rating { BookId = book.Id, UserId = adminUserFromDb.Id, Score = 4, CreatedAt = DateTime.UtcNow.AddDays(-1) }
                        );
                    }
                }
                await dbContext.SaveChangesAsync();
            }
        }
    }
}
