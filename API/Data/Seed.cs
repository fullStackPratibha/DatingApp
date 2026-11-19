using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System;
using API.DTOs;
using System.Security.Cryptography;
using API.Entities;
using System.Text;
using Microsoft.AspNetCore.Mvc.RazorPages.Infrastructure;

namespace API.Data
{
    public class Seed
    {
        public static async Task SeedUsers(AppDbContext context)
        {
            if (await context.Users.AnyAsync()) return;

            var memberData = await File.ReadAllTextAsync("Data/UserSeedData.json");
            var members = JsonSerializer.Deserialize<List<SeedUserDTO>>(memberData);

            if(members == null)
            {
                Console.WriteLine("No members in seed data");
                return;
            }

            using var hmac = new HMACSHA512();


            foreach(var member in members)
            {
                var user = new AppUser
                {
                    Id = member.Id,
                    Email = member.Email,
                    DisplayName = member.DisplayName,
                    ImageUrl = member.ImageUrl,
                    passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes("Pa$$w0rd")),
                    passwordSalt = hmac.Key,
                    Member = new Member
                    {
                        Id = member.Id,
                        DisplayName = member.DisplayName,
                        Description = member.Description,
                        DatofBirth = member.DatofBirth,
                        ImageUrl = member.ImageUrl,
                        Gender = member.Gender,
                        City = member.City,
                        Country = member.Country,
                        LastActive = member.LastActive,
                        Created = member.Created
                    }
                };
                user.Member.Photos.Add(new Photo
                {
                    Url = member.ImageUrl!,
                    MemberId = member.Id

                });

                context.Users.Add(user);
            }
            await context.SaveChangesAsync();
        }
    }
}
