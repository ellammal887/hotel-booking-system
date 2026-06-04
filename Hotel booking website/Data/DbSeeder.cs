using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HotelBookingApi.Models;
using HotelBookingApi.Services;

namespace HotelBookingApi.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // Ensure Database is Created
            await context.Database.EnsureCreatedAsync();

            // 1. Seed Roles
            if (!await context.Roles.AnyAsync())
            {
                var roles = new List<Role>
                {
                    new Role { Id = 1, Name = "Admin" },
                    new Role { Id = 2, Name = "Customer" }
                };
                await context.Roles.AddRangeAsync(roles);
                await context.SaveChangesAsync();
            }

            // 2. Seed Users
            if (!await context.Users.AnyAsync())
            {
                var users = new List<User>
                {
                    new User
                    {
                        Username = "admin",
                        Email = "admin@hotelbooking.com",
                        PasswordHash = PasswordHasher.HashPassword("Admin@123"),
                        RoleId = 1,
                        Name = "Administrator",
                        Phone = "+15550199",
                        CreatedAt = DateTime.UtcNow
                    },
                    new User
                    {
                        Username = "customer",
                        Email = "customer@gmail.com",
                        PasswordHash = PasswordHasher.HashPassword("Customer@123"),
                        RoleId = 2,
                        Name = "John Doe",
                        Phone = "+15550188",
                        CreatedAt = DateTime.UtcNow
                    }
                };
                await context.Users.AddRangeAsync(users);
                await context.SaveChangesAsync();
            }

            // 3. Seed Amenities
            if (!await context.Amenities.AnyAsync())
            {
                var amenities = new List<Amenity>
                {
                    new Amenity { Id = 1, Name = "Free Wi-Fi", Icon = "wifi" },
                    new Amenity { Id = 2, Name = "Swimming Pool", Icon = "droplet" },
                    new Amenity { Id = 3, Name = "Fitness Center", Icon = "activity" },
                    new Amenity { Id = 4, Name = "Free Parking", Icon = "car" },
                    new Amenity { Id = 5, Name = "Restaurant", Icon = "utensils" },
                    new Amenity { Id = 6, Name = "24-Hour Front Desk", Icon = "clock" },
                    new Amenity { Id = 7, Name = "Room Service", Icon = "concierge-bell" },
                    new Amenity { Id = 8, Name = "Air Conditioning", Icon = "wind" },
                    new Amenity { Id = 9, Name = "Spa & Wellness", Icon = "sparkles" },
                    new Amenity { Id = 10, Name = "Pet Friendly", Icon = "heart" }
                };
                await context.Amenities.AddRangeAsync(amenities);
                await context.SaveChangesAsync();
            }

            // 4. Seed Hotels and Rooms
            if (!await context.Hotels.AnyAsync())
            {
                var hotels = new List<Hotel>
                {
                    new Hotel
                    {
                        Name = "The Grand Plaza Hotel",
                        Description = "Experience luxury in the heart of the city. Featuring stunning skyline views, a Michelin-starred restaurant, and world-class spa facilities. Perfect for both business travelers and leisure seekers.",
                        Address = "750 5th Ave",
                        City = "New York",
                        State = "NY",
                        Country = "United States",
                        Rating = 4.8m,
                        ContactNumber = "+12125550100",
                        Email = "info@grandplaza-ny.com",
                        ImageUrl = "/images/hotel1.jpg"
                    },
                    new Hotel
                    {
                        Name = "Ocean Breeze Resort & Spa",
                        Description = "Escape to paradise on the sandy beaches of Miami. Offering gorgeous oceanfront views, three outdoor swimming pools, water sports rentals, and a fully equipped fitness center.",
                        Address = "1001 Ocean Dr",
                        City = "Miami",
                        State = "FL",
                        Country = "United States",
                        Rating = 4.6m,
                        ContactNumber = "+13055550200",
                        Email = "stay@oceanbreeze-miami.com",
                        ImageUrl = "/images/hotel2.jpg"
                    },
                    new Hotel
                    {
                        Name = "Alpine Peaks Luxury Lodge",
                        Description = "Cozy mountainous escape with spectacular alpine views. Features ski-in/ski-out access, rustic fireplaces in every room, outdoor heated pools, and close proximity to winter resort activities.",
                        Address = "1200 Mountain Peak Way",
                        City = "Denver",
                        State = "CO",
                        Country = "United States",
                        Rating = 4.7m,
                        ContactNumber = "+13035550300",
                        Email = "contact@alpinepeaks-co.com",
                        ImageUrl = "/images/hotel3.jpg"
                    }
                };

                await context.Hotels.AddRangeAsync(hotels);
                await context.SaveChangesAsync();

                // Get saved hotels
                var nycHotel = await context.Hotels.FirstOrDefaultAsync(h => h.City == "New York");
                var miamiHotel = await context.Hotels.FirstOrDefaultAsync(h => h.City == "Miami");
                var denverHotel = await context.Hotels.FirstOrDefaultAsync(h => h.City == "Denver");

                // Link Amenities to Hotels
                if (nycHotel != null)
                {
                    nycHotel.HotelAmenities = new List<HotelAmenity>
                    {
                        new HotelAmenity { HotelId = nycHotel.Id, AmenityId = 1 }, // Wi-Fi
                        new HotelAmenity { HotelId = nycHotel.Id, AmenityId = 3 }, // Gym
                        new HotelAmenity { HotelId = nycHotel.Id, AmenityId = 5 }, // Restaurant
                        new HotelAmenity { HotelId = nycHotel.Id, AmenityId = 6 }, // Front Desk
                        new HotelAmenity { HotelId = nycHotel.Id, AmenityId = 7 }, // Room Service
                        new HotelAmenity { HotelId = nycHotel.Id, AmenityId = 8 }  // A/C
                    };
                }

                if (miamiHotel != null)
                {
                    miamiHotel.HotelAmenities = new List<HotelAmenity>
                    {
                        new HotelAmenity { HotelId = miamiHotel.Id, AmenityId = 1 }, // Wi-Fi
                        new HotelAmenity { HotelId = miamiHotel.Id, AmenityId = 2 }, // Pool
                        new HotelAmenity { HotelId = miamiHotel.Id, AmenityId = 4 }, // Parking
                        new HotelAmenity { HotelId = miamiHotel.Id, AmenityId = 5 }, // Restaurant
                        new HotelAmenity { HotelId = miamiHotel.Id, AmenityId = 9 }, // Spa
                        new HotelAmenity { HotelId = miamiHotel.Id, AmenityId = 10 } // Pet Friendly
                    };
                }

                if (denverHotel != null)
                {
                    denverHotel.HotelAmenities = new List<HotelAmenity>
                    {
                        new HotelAmenity { HotelId = denverHotel.Id, AmenityId = 1 }, // Wi-Fi
                        new HotelAmenity { HotelId = denverHotel.Id, AmenityId = 3 }, // Gym
                        new HotelAmenity { HotelId = denverHotel.Id, AmenityId = 4 }, // Parking
                        new HotelAmenity { HotelId = denverHotel.Id, AmenityId = 6 }, // Front desk
                        new HotelAmenity { HotelId = denverHotel.Id, AmenityId = 8 }  // A/C
                    };
                }

                await context.SaveChangesAsync();

                // Add Rooms
                var rooms = new List<Room>();

                if (nycHotel != null)
                {
                    rooms.Add(new Room { HotelId = nycHotel.Id, RoomNumber = "101", RoomType = "Standard Room", Capacity = 2, PricePerNight = 180.00m, IsAvailable = true, ImageUrl = "/images/room-standard.jpg" });
                    rooms.Add(new Room { HotelId = nycHotel.Id, RoomNumber = "102", RoomType = "Deluxe King Room", Capacity = 2, PricePerNight = 250.00m, IsAvailable = true, ImageUrl = "/images/room-deluxe.jpg" });
                    rooms.Add(new Room { HotelId = nycHotel.Id, RoomNumber = "201", RoomType = "Executive Suite", Capacity = 4, PricePerNight = 450.00m, IsAvailable = true, ImageUrl = "/images/room-suite.jpg" });
                }

                if (miamiHotel != null)
                {
                    rooms.Add(new Room { HotelId = miamiHotel.Id, RoomNumber = "101A", RoomType = "Oceanview Studio", Capacity = 2, PricePerNight = 210.00m, IsAvailable = true, ImageUrl = "/images/room-standard.jpg" });
                    rooms.Add(new Room { HotelId = miamiHotel.Id, RoomNumber = "102A", RoomType = "Oceanfront Double", Capacity = 4, PricePerNight = 320.00m, IsAvailable = true, ImageUrl = "/images/room-deluxe.jpg" });
                    rooms.Add(new Room { HotelId = miamiHotel.Id, RoomNumber = "501", RoomType = "Penthouse Suite", Capacity = 6, PricePerNight = 750.00m, IsAvailable = true, ImageUrl = "/images/room-suite.jpg" });
                }

                if (denverHotel != null)
                {
                    rooms.Add(new Room { HotelId = denverHotel.Id, RoomNumber = "101B", RoomType = "Alpine Standard", Capacity = 2, PricePerNight = 140.00m, IsAvailable = true, ImageUrl = "/images/room-standard.jpg" });
                    rooms.Add(new Room { HotelId = denverHotel.Id, RoomNumber = "102B", RoomType = "Mountain Cabin Suite", Capacity = 4, PricePerNight = 230.00m, IsAvailable = true, ImageUrl = "/images/room-deluxe.jpg" });
                }

                await context.Rooms.AddRangeAsync(rooms);
                await context.SaveChangesAsync();
            }

            // 5. Seed Offers
            if (!await context.Offers.AnyAsync())
            {
                var offers = new List<Offer>
                {
                    new Offer
                    {
                        CampaignName = "Welcome Offer",
                        CouponCode = "WELCOME10",
                        DiscountPercentage = 10.00m,
                        StartDate = DateTime.UtcNow.AddDays(-10),
                        EndDate = DateTime.UtcNow.AddYears(1),
                        IsActive = true
                    },
                    new Offer
                    {
                        CampaignName = "Summer Splash Sale",
                        CouponCode = "SUMMER15",
                        DiscountPercentage = 15.00m,
                        StartDate = DateTime.UtcNow.AddDays(-5),
                        EndDate = DateTime.UtcNow.AddMonths(3),
                        IsActive = true
                    },
                    new Offer
                    {
                        CampaignName = "Super Savings Deal",
                        CouponCode = "SAVER20",
                        DiscountPercentage = 20.00m,
                        StartDate = DateTime.UtcNow.AddDays(-2),
                        EndDate = DateTime.UtcNow.AddMonths(6),
                        IsActive = true
                    }
                };
                await context.Offers.AddRangeAsync(offers);
                await context.SaveChangesAsync();
            }
        }
    }
}
