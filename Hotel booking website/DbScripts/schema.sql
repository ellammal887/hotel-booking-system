-- MySQL Database Schema for Hotel Booking Website (Booking.com Inspired)
-- Drop tables in reverse order of foreign keys to avoid constraints errors

SET FOREIGN_KEY_CHECKS = 0;
DROP TABLE IF EXISTS `UserActivityLogs`;
DROP TABLE IF EXISTS `BookingHistory`;
DROP TABLE IF EXISTS `Offers`;
DROP TABLE IF EXISTS `Wishlist`;
DROP TABLE IF EXISTS `Reviews`;
DROP TABLE IF EXISTS `Payments`;
DROP TABLE IF EXISTS `Bookings`;
DROP TABLE IF EXISTS `HotelAmenities`;
DROP TABLE IF EXISTS `Amenities`;
DROP TABLE IF EXISTS `Rooms`;
DROP TABLE IF EXISTS `Hotels`;
DROP TABLE IF EXISTS `Users`;
DROP TABLE IF EXISTS `Roles`;
SET FOREIGN_KEY_CHECKS = 1;

-- 1. Roles Table
CREATE TABLE `Roles` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `Name` VARCHAR(50) NOT NULL UNIQUE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 2. Users Table
CREATE TABLE `Users` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `Username` VARCHAR(50) NOT NULL UNIQUE,
    `Email` VARCHAR(100) NOT NULL UNIQUE,
    `PasswordHash` VARCHAR(255) NOT NULL,
    `RoleId` INT NOT NULL,
    `Name` VARCHAR(100) NOT NULL,
    `Phone` VARCHAR(20) NULL,
    `CreatedAt` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (`RoleId`) REFERENCES `Roles`(`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 3. Hotels Table
CREATE TABLE `Hotels` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `Name` VARCHAR(100) NOT NULL,
    `Description` TEXT NULL,
    `Address` VARCHAR(255) NOT NULL,
    `City` VARCHAR(100) NOT NULL,
    `State` VARCHAR(100) NOT NULL,
    `Country` VARCHAR(100) NOT NULL,
    `Rating` DECIMAL(3, 2) NOT NULL DEFAULT 0.0,
    `ContactNumber` VARCHAR(20) NULL,
    `Email` VARCHAR(100) NULL,
    `ImageUrl` VARCHAR(500) NULL,
    INDEX `idx_hotel_city` (`City`),
    INDEX `idx_hotel_name` (`Name`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 4. Rooms Table
CREATE TABLE `Rooms` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `HotelId` INT NOT NULL,
    `RoomNumber` VARCHAR(20) NOT NULL,
    `RoomType` VARCHAR(50) NOT NULL,
    `Capacity` INT NOT NULL,
    `PricePerNight` DECIMAL(10, 2) NOT NULL,
    `IsAvailable` TINYINT(1) NOT NULL DEFAULT 1,
    `ImageUrl` VARCHAR(500) NULL,
    FOREIGN KEY (`HotelId`) REFERENCES `Hotels`(`Id`) ON DELETE CASCADE,
    INDEX `idx_room_hotel` (`HotelId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 5. Amenities Table
CREATE TABLE `Amenities` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `Name` VARCHAR(50) NOT NULL UNIQUE,
    `Icon` VARCHAR(50) NULL -- FontAwesome or Lucide icon identifier
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 6. HotelAmenities Table (Many-to-Many Bridge)
CREATE TABLE `HotelAmenities` (
    `HotelId` INT NOT NULL,
    `AmenityId` INT NOT NULL,
    PRIMARY KEY (`HotelId`, `AmenityId`),
    FOREIGN KEY (`HotelId`) REFERENCES `Hotels`(`Id`) ON DELETE CASCADE,
    FOREIGN KEY (`AmenityId`) REFERENCES `Amenities`(`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 7. Bookings Table
CREATE TABLE `Bookings` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `UserId` INT NOT NULL,
    `RoomId` INT NOT NULL,
    `CheckInDate` DATE NOT NULL,
    `CheckOutDate` DATE NOT NULL,
    `NumberOfGuests` INT NOT NULL,
    `TotalAmount` DECIMAL(10, 2) NOT NULL,
    `BookingStatus` VARCHAR(50) NOT NULL DEFAULT 'Pending', -- Pending, Confirmed, Cancelled
    `BookingDate` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `ReferenceNumber` VARCHAR(50) NOT NULL UNIQUE,
    FOREIGN KEY (`UserId`) REFERENCES `Users`(`Id`),
    FOREIGN KEY (`RoomId`) REFERENCES `Rooms`(`Id`),
    INDEX `idx_booking_ref` (`ReferenceNumber`),
    INDEX `idx_booking_user` (`UserId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 8. Payments Table
CREATE TABLE `Payments` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `BookingId` INT NOT NULL,
    `Amount` DECIMAL(10, 2) NOT NULL,
    `PaymentDate` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `TransactionReference` VARCHAR(100) NOT NULL UNIQUE,
    `Status` VARCHAR(50) NOT NULL DEFAULT 'Pending', -- Pending, Success, Failed
    FOREIGN KEY (`BookingId`) REFERENCES `Bookings`(`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 9. Reviews Table
CREATE TABLE `Reviews` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `UserId` INT NOT NULL,
    `HotelId` INT NOT NULL,
    `Rating` INT NOT NULL,
    `Comment` TEXT NULL,
    `ReviewDate` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT chk_rating CHECK (`Rating` >= 1 AND `Rating` <= 5),
    FOREIGN KEY (`UserId`) REFERENCES `Users`(`Id`) ON DELETE CASCADE,
    FOREIGN KEY (`HotelId`) REFERENCES `Hotels`(`Id`) ON DELETE CASCADE,
    INDEX `idx_review_hotel` (`HotelId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 10. Wishlist Table
CREATE TABLE `Wishlist` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `UserId` INT NOT NULL,
    `HotelId` INT NOT NULL,
    `AddedAt` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UNIQUE KEY `uq_user_hotel` (`UserId`, `HotelId`),
    FOREIGN KEY (`UserId`) REFERENCES `Users`(`Id`) ON DELETE CASCADE,
    FOREIGN KEY (`HotelId`) REFERENCES `Hotels`(`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 11. Offers Table
CREATE TABLE `Offers` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `CampaignName` VARCHAR(100) NOT NULL,
    `CouponCode` VARCHAR(50) NOT NULL UNIQUE,
    `DiscountPercentage` DECIMAL(5, 2) NOT NULL,
    `StartDate` DATETIME NOT NULL,
    `EndDate` DATETIME NOT NULL,
    `IsActive` TINYINT(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 12. BookingHistory Table
CREATE TABLE `BookingHistory` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `BookingId` INT NOT NULL,
    `Action` VARCHAR(100) NOT NULL, -- Created, StatusUpdate, Cancelled
    `ActionDate` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `Details` TEXT NULL,
    FOREIGN KEY (`BookingId`) REFERENCES `Bookings`(`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 13. UserActivityLogs Table
CREATE TABLE `UserActivityLogs` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `UserId` INT NULL,
    `Action` VARCHAR(255) NOT NULL,
    `Timestamp` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `Details` TEXT NULL,
    FOREIGN KEY (`UserId`) REFERENCES `Users`(`Id`) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ========================================================
-- Seed Data
-- ========================================================

-- Insert Roles
INSERT INTO `Roles` (`Id`, `Name`) VALUES (1, 'Admin'), (2, 'Customer');

-- Insert Initial Amenities
INSERT INTO `Amenities` (`Id`, `Name`, `Icon`) VALUES 
(1, 'Free Wi-Fi', 'wifi'),
(2, 'Swimming Pool', 'droplet'),
(3, 'Fitness Center', 'activity'),
(4, 'Free Parking', 'car'),
(5, 'Restaurant', 'utensils'),
(6, '24-Hour Front Desk', 'clock'),
(7, 'Room Service', 'concierge-bell'),
(8, 'Air Conditioning', 'wind'),
(9, 'Spa & Wellness', 'sparkles'),
(10, 'Pet Friendly', 'heart');

-- Insert Initial Offers
INSERT INTO `Offers` (`CampaignName`, `CouponCode`, `DiscountPercentage`, `StartDate`, `EndDate`, `IsActive`) VALUES 
('Welcome Discount', 'WELCOME10', 10.00, '2026-01-01 00:00:00', '2027-12-31 23:59:59', 1),
('Summer Bonanza', 'SUMMER15', 15.00, '2026-06-01 00:00:00', '2026-08-31 23:59:59', 1),
('Super Saver Deal', 'SAVER20', 20.00, '2026-01-01 00:00:00', '2026-12-31 23:59:59', 1);
