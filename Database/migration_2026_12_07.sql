-- ============================================================================
-- Migration: 2026-12-07
-- Target DB: barangay_maly (MariaDB 10.4+)
-- Adds ResidentStatus, Family Tree origin tracking columns (OriginFamilyId,
-- OriginRelationship), 'Husband' relationship, and updates useraccounts names.
-- ============================================================================

-- 1. Add ResidentStatus and Origin Family Tree tracking columns to residents
ALTER TABLE `residents`
    ADD COLUMN IF NOT EXISTS `ResidentStatus` VARCHAR(20) NOT NULL DEFAULT 'Active' AFTER `Is_Archived`,
    ADD COLUMN IF NOT EXISTS `OriginFamilyId` INT(11) NULL AFTER `ResidentStatus`,
    ADD COLUMN IF NOT EXISTS `OriginRelationship` VARCHAR(50) NULL AFTER `OriginFamilyId`;

-- Backfill ResidentStatus = 'Deceased' for any resident already categorized as 'Deceased'
UPDATE `residents` r
INNER JOIN `residentcategory` rc ON r.ResidentId = rc.ResidentId
INNER JOIN `categories` c ON rc.CategoryId = c.CategoryId
SET r.ResidentStatus = 'Deceased'
WHERE LOWER(TRIM(c.Category)) = 'deceased'
  AND IFNULL(r.ResidentStatus, 'Active') <> 'Deceased';

-- 2. Ensure 'Husband' exists in relationship lookup table (so both Wife & Husband are selectable)
INSERT INTO `relationship` (`relationship`, `DateRegistered`)
SELECT 'Husband', NOW()
WHERE NOT EXISTS (
    SELECT 1 FROM `relationship` WHERE LOWER(TRIM(`relationship`)) = 'husband'
);

-- 3. Update useraccounts cleanly (keeping existing passwords and RecoveryAdmin intact)
UPDATE `useraccounts`
SET `Username` = 'captain', `FirstName` = 'Barangay', `LastName` = 'Captain', `Role` = 'Super Admin', `IsBarangayCaptain` = 1, `UpdatedAt` = NOW()
WHERE `UserId` = 4;

UPDATE `useraccounts`
SET `Username` = 'itadmin', `FirstName` = 'IT', `LastName` = 'Admin', `Role` = 'Super Admin', `IsBarangayCaptain` = 0, `UpdatedAt` = NOW()
WHERE `UserId` = 1;

UPDATE `useraccounts`
SET `Username` = 'kagawad1', `FirstName` = 'Barangay', `LastName` = 'Kagawad 1', `Role` = 'Admin', `IsBarangayCaptain` = 0, `UpdatedAt` = NOW()
WHERE `UserId` = 2;

UPDATE `useraccounts`
SET `Username` = 'kagawad2', `FirstName` = 'Barangay', `LastName` = 'Kagawad 2', `Role` = 'Admin', `IsBarangayCaptain` = 0, `UpdatedAt` = NOW()
WHERE `UserId` = 3;
