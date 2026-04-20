-- =============================================================================
-- Script   : 002_seed_dev_data.sql
-- Purpose  : Optional seed data for local development (demo users, sample
--            content types, etc.). Do NOT run in production.
-- Run once : Yes (dev environments only)
-- =============================================================================

USE [KenticoXperience];
GO

-- ---------------------------------------------------------------------------
-- Example: ensure a dev admin user exists
-- The Kentico DB manager creates an initial administrator automatically.
-- Add additional dev accounts here if your team needs shared test users.
-- ---------------------------------------------------------------------------

-- EXEC Proc_CMS_User_Insert
--     @UserName = 'devuser',
--     @UserPassword = '<hashed-password>',
--     @UserEnabled = 1,
--     ...

PRINT 'Script 002_seed_dev_data.sql completed.';
GO
