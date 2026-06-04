# BookingSphere - Hotel Booking Website (Booking.com Inspired)

BookingSphere is a production-ready full-stack hotel booking application. It allows customers to browse hotels, search locations, filter by pricing, type, ratings, and amenities, manage a wishlist, book rooms via simulated payment checkout, cancel stays, and view audit history. It also features a fully-fledged Admin Panel to manage hotels, rooms, bookings, coupons, and view dashboard analytics and user activity logs.

---

## 🛠️ Technology Stack

* **Frontend**: HTML5, CSS3 (Vanilla Custom Styles), JavaScript (Vanilla JS via Fetch API)
* **Backend**: ASP.NET Core Web API (.NET 8), C#
* **Database**: MySQL Server (designed for Remote/Cloud Hosting)
* **Object Mapping**: AutoMapper
* **Authentication**: JWT (JSON Web Tokens) with Custom SHA256 Password Hashing

---

## 📂 Project Structure

```
/ (C:\Users\Saveetha\Hotel booking website)
  ├── Controllers/               # Web API controllers (Auth, Hotels, Rooms, Bookings, Wishlist, Offers, Admin)
  ├── DTOs/                      # Data Transfer Objects (Auth, Hotel, Room, Booking, Review, Offer, Dashboard)
  ├── Data/                      # DbContext & Database Seeder (DbSeeder.cs)
  ├── DbScripts/                 # MySQL database schema definition (schema.sql)
  ├── Helpers/                   # AutoMapper Mapping profiles
  ├── Models/                    # C# Entity Framework Core models
  ├── Repositories/              # Generic & Specialized Repository classes
  ├── Services/                  # Business logic services (Token, Hotel, Booking, Dashboard)
  ├── wwwroot/                   # Static Frontend Files (served by ASP.NET Core)
  │   ├── css/                   # Custom vanilla styling (styles.css)
  │   ├── js/                    # Main app state, session, and fetch wrapper (app.js)
  │   └── images/                # Mock hotel and room preview images
  │   ├── index.html             # Search & Home page
  │   ├── login.html             # Login card
  │   ├── register.html          # Signup card
  │   ├── hotels.html            # Listings & filters
  │   ├── hotel-details.html     # Details, rooms, and reviews
  │   ├── booking.html           # Coupon and simulated payment checkout
  │   ├── confirmation.html      # Receipt and printing actions
  │   ├── booking-history.html   # Customer profile and reservations
  │   ├── wishlist.html          # Favorite hotels bookmarks
  │   └── admin.html             # Admin stats widgets and CRUD tables
  ├── appsettings.json           # Database connection & JWT config
  ├── Program.cs                 # Main entrypoint, services configuration, and seeding trigger
  └── HotelBookingApi.csproj     # MSBuild C# project file
```

---

## ⚙️ Connection Configuration

To comply with the strict development guidelines, **LocalDB/localhost SQL Server is not used**. Instead, the application connects to a remote MySQL Database.

1. Open `appsettings.json`.
2. Locate the `ConnectionStrings` section and configure your remote MySQL Server details:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=YOUR_SERVER_IP;Port=3306;Database=HotelBookingDB;User=YOUR_USERNAME;Password=YOUR_PASSWORD;"
   }
   ```
3. Set your custom JWT settings key for token signing:
   ```json
   "JwtSettings": {
     "Key": "SuperSecretKeyForHotelBookingApiJWTTokenGenerationSecure256Bit",
     "Issuer": "HotelBookingApi",
     "Audience": "HotelBookingFrontend"
   }
   ```

---

## 🗄️ Database Setup

### Option 1: Execute SQL Script (Recommended)
Connect to your remote MySQL server using a client (like MySQL Workbench, DBeaver, or command line) and run the script located in:
👉 [DbScripts/schema.sql](file:///C:/Users/Saveetha/Hotel%20booking%20website/DbScripts/schema.sql)

This script drops existing tables (in constraint order) and recreates:
* `Roles`, `Users`, `Hotels`, `Rooms`, `Amenities`, `HotelAmenities`, `Bookings`, `Payments`, `Reviews`, `Wishlist`, `Offers`, `BookingHistory`, and `UserActivityLogs`.
* Seeds default roles, static amenities list, and welcome promo discount coupon codes.

### Option 2: Automatic EF Core Initialization
If you input your remote database credentials in `appsettings.json` and run the application, the `DbSeeder.cs` will automatically:
1. Ensure the schema and tables are generated.
2. Seed default data including roles, amenities, coupon offers, test hotels, and room types.

---

## 🔑 Test Credentials

The database contains default seeded accounts for testing immediately after connection:

### 👤 Customer User
* **Username**: `customer`
* **Password**: `Customer@123`
* *Capabilities*: Search, filter, view bookings history, cancel, wishlist, leave reviews.

### 👑 Admin User
* **Username**: `admin`
* **Password**: `Admin@123`
* *Capabilities*: Access Admin Panel, view metrics, review user logs, perform CRUD on hotels/rooms/offers.

---

## 🚀 Running the Application Locally

Since the frontend is bundled in `wwwroot`, both the API server and the client pages run together on a single port.

1. Open a command prompt or terminal in the project directory:
   ```bash
   dotnet run
   ```
2. The application will start. By default, it will listen on `http://localhost:5185` (or check your console output for the assigned port).
3. Access the application:
   * **Home Web Page**: Open [http://localhost:5185/index.html](http://localhost:5185/index.html) in your browser.
   * **Swagger API Documentation**: Open [http://localhost:5185/swagger/index.html](http://localhost:5185/swagger/index.html) to interact with and test all RESTful endpoints.
