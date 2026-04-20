-- =============================================================================
-- Script   : 001_initial_setup.sql
-- Purpose  : Post-install configuration applied after the Kentico DB manager
--            creates the initial database.
-- Run once : Yes
-- =============================================================================

USE [KenticoXperience];
GO

-- ---------------------------------------------------------------------------
-- Set the site URL for the default channel so local dev resolves correctly
-- ---------------------------------------------------------------------------
-- UPDATE CMS_WebChannel
-- SET WebChannelDomain = 'localhost:5001'
-- WHERE WebChannelName = 'DefaultChannel';

-- ---------------------------------------------------------------------------
-- Enable developer-friendly settings in the local environment
-- ---------------------------------------------------------------------------
-- UPDATE CMS_SettingsKey
-- SET KeyValue = 'true'
-- WHERE KeyName = 'CMSDebugEverything' AND SiteID IS NULL;

-- ---------------------------------------------------------------------------
-- Add additional setup statements below
-- ---------------------------------------------------------------------------

PRINT 'Script 001_initial_setup.sql completed.';
GO
