# For a fresh local installation only. Existing databases are never overwritten.
param([ValidatePattern('^CourseCompass(_Test_[a-f0-9]{32})?$')][string]$Database = 'CourseCompass')
$ErrorActionPreference = 'Stop'
$catalog = [IO.File]::ReadAllText((Join-Path $PSScriptRoot '..\WACourseCompass\App_Data\courses.json'))
$seed = [IO.File]::ReadAllText((Join-Path $PSScriptRoot 'ImportCourses.sql'))
$server = 'Server=.\SQLEXPRESS;Integrated Security=True;Encrypt=True;TrustServerCertificate=True'
$db = [System.Data.SqlClient.SqlConnection]::new("$server;Database=master")
Push-Location (Join-Path $PSScriptRoot '..')
try {
    $db.Open()
    $cmd = $db.CreateCommand()
    $cmd.CommandText = 'SELECT DB_ID(@name)'
    $cmd.Parameters.Add('@name', [System.Data.SqlDbType]::NVarChar, 128).Value = $Database
    if ($cmd.ExecuteScalar() -isnot [DBNull]) { throw "Database $Database already exists." }

    dotnet tool restore
    if ($LASTEXITCODE) { throw 'EF tool restore failed.' }
    dotnet ef database update --project WACourseCompass --configuration Release --connection "$server;Database=$Database"
    if ($LASTEXITCODE) { throw 'EF migration failed.' }

    $db.ChangeDatabase($Database)
    $cmd.Parameters.Clear()
    $cmd.CommandText = $seed
    $cmd.Parameters.Add('@expectedDatabase', [System.Data.SqlDbType]::NVarChar, 128).Value = $Database
    $cmd.Parameters.Add('@catalog', [System.Data.SqlDbType]::NVarChar, -1).Value = $catalog
    [void]$cmd.ExecuteNonQuery()
    $cmd.CommandText = 'SELECT COUNT(*) FROM dbo.Courses'
    Write-Output "Imported $($cmd.ExecuteScalar()) courses into $Database."
} finally {
    $db.Dispose()
    Pop-Location
}
