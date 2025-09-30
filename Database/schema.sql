-- EAV System Database Schema
-- PostgreSQL 12+ required

-- Create database (run this manually if needed)
-- CREATE DATABASE eav_demo;
-- CREATE DATABASE eav_demo_dev;

-- Connect to eav_demo database before running the rest

-- Additional Data String Table
CREATE TABLE IF NOT EXISTS additional_data_string (
    user_id BIGINT NOT NULL,
    field_name VARCHAR(255) NOT NULL,
    field_value TEXT,
    version_id BIGINT NOT NULL,
    created_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT NOW(),
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    
    CONSTRAINT pk_additional_data_string PRIMARY KEY (user_id, field_name, version_id)
);

-- Additional Data Long Table
CREATE TABLE IF NOT EXISTS additional_data_long (
    user_id BIGINT NOT NULL,
    field_name VARCHAR(255) NOT NULL,
    field_value BIGINT,
    version_id BIGINT NOT NULL,
    created_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT NOW(),
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    
    CONSTRAINT pk_additional_data_long PRIMARY KEY (user_id, field_name, version_id)
);

-- Additional Data Decimal Table
CREATE TABLE IF NOT EXISTS additional_data_decimal (
    user_id BIGINT NOT NULL,
    field_name VARCHAR(255) NOT NULL,
    field_value DECIMAL(18,6),
    version_id BIGINT NOT NULL,
    created_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT NOW(),
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    
    CONSTRAINT pk_additional_data_decimal PRIMARY KEY (user_id, field_name, version_id)
);

-- Additional Data Date Table
CREATE TABLE IF NOT EXISTS additional_data_date (
    user_id BIGINT NOT NULL,
    field_name VARCHAR(255) NOT NULL,
    field_value TIMESTAMP WITH TIME ZONE,
    version_id BIGINT NOT NULL,
    created_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT NOW(),
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    
    CONSTRAINT pk_additional_data_date PRIMARY KEY (user_id, field_name, version_id)
);

-- Indexes for better performance

-- String table indexes
CREATE INDEX IF NOT EXISTS idx_additional_data_string_user_version 
    ON additional_data_string (user_id, version_id) 
    WHERE is_deleted = FALSE;

CREATE INDEX IF NOT EXISTS idx_additional_data_string_user_field 
    ON additional_data_string (user_id, field_name) 
    WHERE is_deleted = FALSE;

CREATE INDEX IF NOT EXISTS idx_additional_data_string_created_at 
    ON additional_data_string (created_at);

-- Long table indexes
CREATE INDEX IF NOT EXISTS idx_additional_data_long_user_version 
    ON additional_data_long (user_id, version_id) 
    WHERE is_deleted = FALSE;

CREATE INDEX IF NOT EXISTS idx_additional_data_long_user_field 
    ON additional_data_long (user_id, field_name) 
    WHERE is_deleted = FALSE;

CREATE INDEX IF NOT EXISTS idx_additional_data_long_created_at 
    ON additional_data_long (created_at);

-- Decimal table indexes
CREATE INDEX IF NOT EXISTS idx_additional_data_decimal_user_version 
    ON additional_data_decimal (user_id, version_id) 
    WHERE is_deleted = FALSE;

CREATE INDEX IF NOT EXISTS idx_additional_data_decimal_user_field 
    ON additional_data_decimal (user_id, field_name) 
    WHERE is_deleted = FALSE;

CREATE INDEX IF NOT EXISTS idx_additional_data_decimal_created_at 
    ON additional_data_decimal (created_at);

-- Date table indexes
CREATE INDEX IF NOT EXISTS idx_additional_data_date_user_version 
    ON additional_data_date (user_id, version_id) 
    WHERE is_deleted = FALSE;

CREATE INDEX IF NOT EXISTS idx_additional_data_date_user_field 
    ON additional_data_date (user_id, field_name) 
    WHERE is_deleted = FALSE;

CREATE INDEX IF NOT EXISTS idx_additional_data_date_created_at 
    ON additional_data_date (created_at);

-- Optional: Create user table for referential integrity (if needed)
-- Uncomment if you want to enforce foreign key constraints

/*
CREATE TABLE IF NOT EXISTS users (
    id BIGINT PRIMARY KEY,
    username VARCHAR(255) NOT NULL UNIQUE,
    email VARCHAR(255),
    created_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT NOW()
);

-- Add foreign key constraints
ALTER TABLE additional_data_string 
    ADD CONSTRAINT fk_additional_data_string_user_id 
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE;

ALTER TABLE additional_data_long 
    ADD CONSTRAINT fk_additional_data_long_user_id 
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE;

ALTER TABLE additional_data_decimal 
    ADD CONSTRAINT fk_additional_data_decimal_user_id 
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE;

ALTER TABLE additional_data_date 
    ADD CONSTRAINT fk_additional_data_date_user_id 
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE;
*/

-- Sample data for testing (optional)
-- Uncomment to insert test data

/*
-- Insert test users (if using users table)
INSERT INTO users (id, username, email) VALUES
(1001, 'john.doe', 'john.doe@example.com'),
(1002, 'jane.smith', 'jane.smith@example.com'),
(1003, 'bob.wilson', 'bob.wilson@example.com')
ON CONFLICT (id) DO NOTHING;

-- Insert sample additional data
INSERT INTO additional_data_string (user_id, field_name, field_value, version_id) VALUES
(1001, 'Name', 'John Doe', 1),
(1001, 'Department', 'Engineering', 1),
(1002, 'Name', 'Jane Smith', 1),
(1002, 'Position', 'Senior Developer', 1)
ON CONFLICT DO NOTHING;

INSERT INTO additional_data_long (user_id, field_name, field_value, version_id) VALUES
(1001, 'Age', 30, 1),
(1001, 'EmployeeId', 12345, 1),
(1002, 'Age', 28, 1),
(1002, 'EmployeeId', 12346, 1)
ON CONFLICT DO NOTHING;

INSERT INTO additional_data_decimal (user_id, field_name, field_value, version_id) VALUES
(1001, 'Salary', 75000.50, 1),
(1002, 'Salary', 85000.75, 1)
ON CONFLICT DO NOTHING;

INSERT INTO additional_data_date (user_id, field_name, field_value, version_id) VALUES
(1001, 'HireDate', '2023-01-15T00:00:00Z', 1),
(1002, 'HireDate', '2022-03-10T00:00:00Z', 1)
ON CONFLICT DO NOTHING;
*/

-- Verification queries
-- Use these to verify the setup

/*
-- Check table structures
\d additional_data_string
\d additional_data_long
\d additional_data_decimal
\d additional_data_date

-- Check indexes
\di

-- Count records in each table
SELECT 'additional_data_string' as table_name, COUNT(*) as record_count FROM additional_data_string
UNION ALL
SELECT 'additional_data_long', COUNT(*) FROM additional_data_long
UNION ALL
SELECT 'additional_data_decimal', COUNT(*) FROM additional_data_decimal
UNION ALL
SELECT 'additional_data_date', COUNT(*) FROM additional_data_date;

-- Sample query to get all data for a user
SELECT 
    'string' as data_type, 
    field_name, 
    field_value as value,
    version_id,
    created_at
FROM additional_data_string 
WHERE user_id = 1001 AND is_deleted = false
UNION ALL
SELECT 
    'long' as data_type, 
    field_name, 
    field_value::text as value,
    version_id,
    created_at
FROM additional_data_long 
WHERE user_id = 1001 AND is_deleted = false
UNION ALL
SELECT 
    'decimal' as data_type, 
    field_name, 
    field_value::text as value,
    version_id,
    created_at
FROM additional_data_decimal 
WHERE user_id = 1001 AND is_deleted = false
UNION ALL
SELECT 
    'date' as data_type, 
    field_name, 
    field_value::text as value,
    version_id,
    created_at
FROM additional_data_date 
WHERE user_id = 1001 AND is_deleted = false
ORDER BY version_id, field_name;
*/