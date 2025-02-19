

USE master
GO

DROP DATABASE IF EXISTS BlazorCalendarDB
GO


CREATE DATABASE BlazorCalendarDB
GO


DROP LOGIN blazor_admin
GO

CREATE LOGIN blazor_admin WITH PASSWORD = 'My_StrongP@ssw0rd123'
GO


USE BlazorCalendarDB
GO

CREATE USER blazor_admin FOR LOGIN blazor_admin
GO

ALTER ROLE db_owner ADD MEMBER blazor_admin
GO

