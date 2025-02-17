

USE master
GO

DROP DATABASE IF EXISTS BlazorCalendarDB
GO


CREATE DATABASE BlazorCalendarDB
GO



CREATE LOGIN blazor_admin WITH PASSWORD = 'my_blazor_calendar_$1'



USE BlazorCalendarDB
GO

CREATE USER blazor_admin FOR LOGIN blazor_admin
GO

ALTER ROLE db_owner ADD MEMBER blazor_admin
GO

