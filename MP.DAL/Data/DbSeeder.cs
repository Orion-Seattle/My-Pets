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

        if (!await context.Species.AnyAsync())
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
            var bird = await context.Species.FirstOrDefaultAsync(s => s.Name == "Bird");
            var rodent = await context.Species.FirstOrDefaultAsync(s => s.Name == "Rodent");

            var breeds = new List<Breed>();

            if (dog != null)
            {
                breeds.Add(new Breed { Name = "Dog Mixed", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Afghan Hound", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Akita Inu", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Alaskan Malamute", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "American Bulldog", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "American Staffordshire Terrier", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Australian Shepherd", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Basset Hound", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Beagle", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Belgian Malinois", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Bernese Mountain Dog", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Bichon Frise", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Bloodhound", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Border Collie", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Boston Terrier", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Boxer", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Bull Terrier", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Cane Corso", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Caucasian Shepherd", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Central Asian Shepherd (Alabai)", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Chihuahua", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Chow Chow", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Cocker Spaniel", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Collie", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Dachshund", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Dalmatian", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Doberman Pinscher", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "English Bulldog", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "English Mastiff", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "French Bulldog", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "German Shepherd", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "German Shorthaired Pointer (Kurzhaar)", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Golden Retriever", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Great Dane", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Greyhound", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Irish Setter", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Jack Russell Terrier", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Labrador Retriever", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Maltese", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Miniature Pinscher", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Papillon", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Pekingese", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Pit Bull Terrier", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Pomeranian", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Poodle", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Pug", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Rottweiler", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Samoyed", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Scottish Terrier", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Shiba Inu", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Shih Tzu", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Siberian Husky", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "St. Bernard", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Tibetan Mastiff", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Welsh Corgi", SpeciesId = dog.Id });
                breeds.Add(new Breed { Name = "Yorkshire Terrier", SpeciesId = dog.Id });
            }

            if (cat != null)
            {
                breeds.Add(new Breed { Name = "Cat Mixed", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Abyssinian", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "American Curl", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "American Shorthair", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Balinese", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Bengal", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Bombay", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "British Longhair", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "British Shorthair", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Burmese", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Burmilla", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Chartreux", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Cornish Rex", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Devon Rex", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Don Sphynx", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Egyptian Mau", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Exotic Shorthair", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Havana Brown", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Himalayan", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Japanese Bobtail", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Korat", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Kurilian Bobtail", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "LaPerm", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Lykoi", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Maine Coon", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Manx", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Munchkin", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Nebelung", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Neva Masquerade", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Norwegian Forest Cat", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Ocicat", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Oriental Shorthair", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Persian", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Peterbald", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Ragamuffin", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Ragdoll", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Russian Blue", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Savannah", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Scottish Fold", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Scottish Straight", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Selkirk Rex", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Serengeti", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Siamese", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Siberian", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Singapura", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Snowshoe", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Somali", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Sphynx", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Thai", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Tonkinese", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Toyger", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Turkish Angora", SpeciesId = cat.Id });
                breeds.Add(new Breed { Name = "Turkish Van", SpeciesId = cat.Id });
            }

            if (bird != null)
            {
                breeds.Add(new Breed { Name = "Bird Mixed", SpeciesId = bird.Id });
                breeds.Add(new Breed { Name = "African Grey Parrot", SpeciesId = bird.Id });
                breeds.Add(new Breed { Name = "Amazon Parrot", SpeciesId = bird.Id });
                breeds.Add(new Breed { Name = "Budgerigar (Parakeet)", SpeciesId = bird.Id });
                breeds.Add(new Breed { Name = "Canary", SpeciesId = bird.Id });
                breeds.Add(new Breed { Name = "Cockatiel", SpeciesId = bird.Id });
                breeds.Add(new Breed { Name = "Cockatoo", SpeciesId = bird.Id });
                breeds.Add(new Breed { Name = "Conure", SpeciesId = bird.Id });
                breeds.Add(new Breed { Name = "Dove / Pigeon", SpeciesId = bird.Id });
                breeds.Add(new Breed { Name = "Eclectus Parrot", SpeciesId = bird.Id });
                breeds.Add(new Breed { Name = "Finch", SpeciesId = bird.Id });
                breeds.Add(new Breed { Name = "Lovebird", SpeciesId = bird.Id });
                breeds.Add(new Breed { Name = "Macaw", SpeciesId = bird.Id });
                breeds.Add(new Breed { Name = "Quaker Parrot", SpeciesId = bird.Id });
                breeds.Add(new Breed { Name = "Rosella", SpeciesId = bird.Id });
            }

            if (rodent != null)
            {
                breeds.Add(new Breed { Name = "Rodent Mixed", SpeciesId = rodent.Id });
                breeds.Add(new Breed { Name = "Chinchilla", SpeciesId = rodent.Id });
                breeds.Add(new Breed { Name = "Degu", SpeciesId = rodent.Id });
                breeds.Add(new Breed { Name = "Fancy Mouse", SpeciesId = rodent.Id });
                breeds.Add(new Breed { Name = "Fancy Rat", SpeciesId = rodent.Id });
                breeds.Add(new Breed { Name = "Gerbil", SpeciesId = rodent.Id });
                breeds.Add(new Breed { Name = "Guinea Pig (Abyssinian)", SpeciesId = rodent.Id });
                breeds.Add(new Breed { Name = "Guinea Pig (American)", SpeciesId = rodent.Id });
                breeds.Add(new Breed { Name = "Guinea Pig (Peruvian)", SpeciesId = rodent.Id });
                breeds.Add(new Breed { Name = "Guinea Pig (Skinny Pig)", SpeciesId = rodent.Id });
                breeds.Add(new Breed { Name = "Hamster (Campbell's)", SpeciesId = rodent.Id });
                breeds.Add(new Breed { Name = "Hamster (Chinese)", SpeciesId = rodent.Id });
                breeds.Add(new Breed { Name = "Hamster (Roborovski)", SpeciesId = rodent.Id });
                breeds.Add(new Breed { Name = "Hamster (Syrian)", SpeciesId = rodent.Id });
                breeds.Add(new Breed { Name = "Hamster (Winter White / Jungar)", SpeciesId = rodent.Id });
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
                new() { Name = "Blood Test" },
                new() { Name = "Urine Test" },
                new() { Name = "Ultrasound" },
                new() { Name = "Prescription" },
                new() { Name = "Other" }
            };

            await context.DocumentTypes.AddRangeAsync(docTypes);
            await context.SaveChangesAsync();
        }
    }
}
