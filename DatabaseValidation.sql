-- ===================================================
-- APARTMAN OTOMASYONU - DATABASE VALIDATION SCRIPT
-- ===================================================

-- 1. SCHEMA KONTROLÜ
SELECT 'Schema Check' as test_name, 
       CASE WHEN EXISTS (SELECT 1 FROM information_schema.schemata WHERE schema_name = 'apartman') 
       THEN 'PASS ✓' ELSE 'FAIL ✗' END as result;

-- 2. USERS TABLOSU KONTROLÜ
SELECT 'Users Table' as test_name,
       CASE WHEN EXISTS (SELECT 1 FROM information_schema.tables WHERE table_schema = 'apartman' AND table_name = 'Users')
       THEN 'PASS ✓' ELSE 'FAIL ✗' END as result;

-- 3. USERS KOLONLARI
SELECT 
    'Users Columns' as test_name,
    column_name,
    data_type,
    is_nullable,
    character_maximum_length
FROM information_schema.columns
WHERE table_schema = 'apartman' AND table_name = 'Users'
ORDER BY ordinal_position;

-- 4. USERS INDEXES
SELECT 
    'Users Indexes' as test_name,
    indexname,
    indexdef
FROM pg_indexes
WHERE schemaname = 'apartman' AND tablename = 'Users';

-- 5. TÜM TABLOLAR
SELECT 
    'All Tables' as test_name,
    table_schema,
    table_name
FROM information_schema.tables
WHERE table_schema IN ('apartman', 'public') 
  AND table_type = 'BASE TABLE'
ORDER BY table_schema, table_name;

-- 6. ADMIN KULLANICISI KONTROLÜ
SELECT 'Admin User' as test_name,
       CASE WHEN EXISTS (SELECT 1 FROM apartman."Users" WHERE "Email" = 'admin@apartman.local')
       THEN 'PASS ✓' ELSE 'FAIL ✗' END as result;

-- 7. ADMIN DETAYI (Şifre hash'ini göstermeden)
SELECT 
    "Id",
    "FullName",
    "Email",
    "Role",
    "CreatedAt",
    'Hidden' as "PasswordHash"
FROM apartman."Users"
WHERE "Email" = 'admin@apartman.local';

-- 8. KULLANICI SAYILARI
SELECT 
    'User Counts By Role' as test_name,
    "Role",
    COUNT(*) as user_count
FROM apartman."Users"
GROUP BY "Role";

-- 9. MİGRATION GEÇMİŞİ
SELECT "MigrationId", "ProductVersion"
FROM "__EFMigrationsHistory"
ORDER BY "MigrationId";
