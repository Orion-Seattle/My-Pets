using Microsoft.EntityFrameworkCore;
using MP.Common.Enums;
using MP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.DAL.Data;

public class DbSeeder
{
    public static async Task SeedAsync(MpDbContext context)
    {
        if (!await context.Users.AnyAsync(u => u.Username == "admin"))
        {
            var adminId = Guid.NewGuid();
            var adminUser = new User
            {
                Id = adminId,
                Lastname = "system",
                Firstname = "admin",
                Middlename = "mp",
                Username = "admin",
                Email = "darkdragonqoot@gmail.com",
                Role = Role.Admin,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin"),
                IsEmailConfirmed = true,
                EmailConfirmToken = null,
                EmailConfirmTokenExpires = null
            };

            await context.Users.AddAsync(adminUser);
            await context.SaveChangesAsync();
        }

        if(!await context.Species.AnyAsync())
        {
            var species = new List<Species>
            {
                new() { Name = "Cat" },
                new() { Name = "Dog" },
                new() { Name = "Bird" },
                new() { Name = "Rodent" }
            };

            await context.Species.AddRangeAsync(species);
            await context.SaveChangesAsync();
        }

        if (!await context.Breeds.AnyAsync())
        {
            var dog = await context.Species.FirstOrDefaultAsync(s => s.Name == "Dog");
            var cat = await context.Species.FirstOrDefaultAsync(s => s.Name == "Cat");

            var breeds = new List<Breed>();

            if (dog != null)
            {
                breeds.Add(new Breed { Name = "Dog Mixed", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Labrador Retriever", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "German_Shepherd", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Bulldog", SpeciesId = dog.Id });
            }

            if (cat != null)
            {
                breeds.Add(new Breed { Name = "Cat Mixed", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Maine Coon", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Sphynx", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "British_Shorthair", SpeciesId = cat.Id });
            }

            await context.Breeds.AddRangeAsync(breeds);
            await context.SaveChangesAsync();
        }

        if (!await context.DocumentTypes.AnyAsync())
        {
            var docTypes = new List<DocumentType>
            {
                new() { Name = "Passport" },
                new() { Name = "Extract"},
                new() { Name = "Vaccination" },
                new() { Name = "Blood_Test" },
                new() { Name = "Urine_Test" },
                new() { Name = "Ultrasound" },
                new() { Name = "Prescription" },
                new() { Name = "Other" }
            };

            await context.DocumentTypes.AddRangeAsync(docTypes);
            await context.SaveChangesAsync();
        }
    }
}
