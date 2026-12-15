-- ============================================================================
-- Barangay Maly Information Management System — Schema Migration (2026-12-02)
-- Compatible with MariaDB 10.4+ (XAMPP)
-- ============================================================================

USE `barangay_maly`;

-- 1. Create streetnames table and seed the 28 Barangay Maly Subdivisions / Puroks
CREATE TABLE IF NOT EXISTS `streetnames` (
    `StreetId` INT(11) NOT NULL AUTO_INCREMENT PRIMARY KEY,
    `StreetName` VARCHAR(150) NOT NULL UNIQUE,
    `IsActive` TINYINT(1) NOT NULL DEFAULT 1,
    `CreatedAt` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT IGNORE INTO `streetnames` (`StreetName`) VALUES
    ('Old Rizcon'),
    ('Area 1 Sta. Cecilia'),
    ('Area 2 Sta. Cecilia'),
    ('Area 3A Sta. Cecilia'),
    ('Area 3B Sta. Cecilia'),
    ('Area 3C Sta. Cecilia'),
    ('Area 4 Sta. Cecilia'),
    ('General Luna'),
    ('Alfonso'),
    ('Libongco'),
    ('Cristi'),
    ('Lorenzo'),
    ('Natividad'),
    ('Agustin'),
    ('Remedios'),
    ('Daang Bakal'),
    ('Maly-Marang Road'),
    ('Agustin Ext.'),
    ('Netra Subdivision'),
    ('Bendia Subdivision'),
    ('Mahogany Subdivision'),
    ('Daang Tubo'),
    ('B.S. Farm'),
    ('Sorrento Village'),
    ('Sipak'),
    ('Miranda Compound'),
    ('Ibiza Townhomes'),
    ('Clayton Heights');

-- Preserve any existing street names already stored in address
INSERT IGNORE INTO `streetnames` (`StreetName`)
SELECT DISTINCT TRIM(`StreetName`)
FROM `address`
WHERE `StreetName` IS NOT NULL AND TRIM(`StreetName`) <> '';

-- 2. Alter address table: add PhaseNumber, allow Block/Lot NULL, drop legacy fields
ALTER TABLE `address`
    ADD COLUMN IF NOT EXISTS `PhaseNumber` VARCHAR(50) NULL AFTER `LotNumber`;

ALTER TABLE `address`
    MODIFY COLUMN `BlockNumber` VARCHAR(20) NULL,
    MODIFY COLUMN `LotNumber` VARCHAR(20) NULL;

ALTER TABLE `address`
    DROP COLUMN IF EXISTS `Village`,
    DROP COLUMN IF EXISTS `Subdivision`,
    DROP COLUMN IF EXISTS `Compound`,
    DROP COLUMN IF EXISTS `Barangay`,
    DROP COLUMN IF EXISTS `Municipality`,
    DROP COLUMN IF EXISTS `Province`;

-- 3. Alter household table: remove HouseholdNumber (PK HouseholdID remains) & add Is_Archived
ALTER TABLE `household`
    DROP COLUMN IF EXISTS `HouseholdNumber`,
    ADD COLUMN IF NOT EXISTS `Is_Archived` TINYINT(1) NOT NULL DEFAULT 0;

-- 4. Alter residents table: allow NULL HouseholdId so simplified Excel import works cleanly
ALTER TABLE `residents`
    MODIFY COLUMN `HouseholdId` INT(11) NULL;

-- 5. Alter residentaid table: add Is_Archived for Archive / Retrieve Recycle Bin
ALTER TABLE `residentaid`
    ADD COLUMN IF NOT EXISTS `Is_Archived` TINYINT(1) NOT NULL DEFAULT 0;

-- 6. Clean up any duplicate Head entries in familymembers
DELETE FROM `familymembers`
WHERE LOWER(TRIM(`RelationshipType`)) = 'head'
   OR `ResidentId` IN (SELECT `ResidentId` FROM `familyhead`);
