-- Migration: Add ResidencyStartDate to residents table for Residency Duration tracking
-- Date: 2026-12-14
-- Description: Stores the date a resident began living in Barangay Maly so the system
--              can accurately compute length of residency (years & months) across forms,
--              resident tables, bulk import, and reports.

SET @col_exists := (
    SELECT COUNT(*)
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
      AND TABLE_NAME = 'residents'
      AND COLUMN_NAME = 'ResidencyStartDate'
);

SET @ddl := IF(
    @col_exists = 0,
    'ALTER TABLE residents ADD COLUMN ResidencyStartDate DATE NULL AFTER DateOfBirth',
    'SELECT ''ResidencyStartDate already exists'' AS info'
);

PREPARE stmt FROM @ddl;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;
