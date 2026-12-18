SET NOCOUNT ON;
SET XACT_ABORT ON;
IF DB_NAME() <> @expectedDatabase THROW 50001, 'Select CourseCompass first.', 1;
IF ISJSON(@catalog, ARRAY) <> 1 OR NOT EXISTS (SELECT 1 FROM OPENJSON(@catalog))
    THROW 50002, 'Expected a nonempty course array.', 1;

BEGIN TRANSACTION;
IF EXISTS (SELECT 1 FROM dbo.Courses WITH (TABLOCKX)) THROW 50003, 'Catalog must be empty.', 1;
SET IDENTITY_INSERT dbo.Courses ON;
INSERT dbo.Courses (Id, Degree, Course_Name, Course_Code, Summary, Course_Description, Category, Duration, Icon, Color)
SELECT Id, Degree, Course_Name, Course_Code, Summary, Course_Description, Category, Duration, Icon, Color
FROM OPENJSON(@catalog) WITH (
    Id int, Degree nvarchar(max), Course_Name nvarchar(max), Course_Code nvarchar(max),
    Summary nvarchar(max), Course_Description nvarchar(max), Category nvarchar(max),
    Duration nvarchar(max), Icon nvarchar(max), Color nvarchar(max)
);
SET IDENTITY_INSERT dbo.Courses OFF;

INSERT dbo.CourseStrands (CourseId, Position, Strand)
SELECT JSON_VALUE(c.value, '$.Id'), a.[key], a.value
FROM OPENJSON(@catalog) c
CROSS APPLY OPENJSON(c.value, '$.Strand') a;

INSERT dbo.CourseCareers (CourseId, Position, Career)
SELECT JSON_VALUE(c.value, '$.Id'), a.[key], a.value
FROM OPENJSON(@catalog) c
CROSS APPLY OPENJSON(c.value, '$.Careers') a;

INSERT dbo.CourseColleges (CourseId, Position, College)
SELECT JSON_VALUE(c.value, '$.Id'), a.[key], a.value
FROM OPENJSON(@catalog) c
CROSS APPLY OPENJSON(c.value, '$.Colleges') a;

COMMIT;
