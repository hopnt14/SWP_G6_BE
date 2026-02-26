-- Script để reset database HRM_System

USE master;
GO

-- Đóng tất cả các kết nối đến database
ALTER DATABASE HRM_System SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO

-- Xóa database
DROP DATABASE IF EXISTS HRM_System;
GO

-- Tạo lại database
CREATE DATABASE HRM_System;
GO

PRINT 'Database HRM_System đã được reset thành công!';
PRINT 'Vui lòng khởi động lại backend để load dữ liệu mới.';
