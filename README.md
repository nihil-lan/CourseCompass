# CourseCompass

CourseCompass helps students explore college courses by strand, area of interest, school, career path, and keywords.

## Run the project

Use .NET 10 and SQL Server Express 2022 or later. On a new Windows machine with an empty local SQL Express instance, run `./Database/CreateDatabase.ps1` from PowerShell in the repository root once. This creates the CourseCompass database and imports the bundled catalog. Skip this step if the database already exists.

The default connection uses Windows authentication on `.\SQLEXPRESS` and trusts the local development certificate. To use another instance, set `ConnectionStrings__CourseCompass` to a connection string for a database with the same schema. Use a validated server certificate outside local development.

Open `WACourseCompass.sln` in Visual Studio and run the project with **F5** or **Ctrl+F5**. You can also run it from the project folder with:

```powershell
dotnet run --project WACourseCompass/WACourseCompass.csproj
```

## Follow a course edit

1. The browser sends the form to `CourseController.Edit`. ASP.NET checks the editor role, anti-forgery token and validation attributes.
2. `CourseInput.ToCourse()` checks the lists and converts the form to a course. The controller keeps its original ID and course code.
3. `EfCourseRepository.UpdateCourseAsync()` checks the new title and saves the course with its lists. A transaction keeps the changes together if a save fails.
4. `ApplicationDbContext` maps the four tables. For example, a course with three careers has three rows in CourseCareers with the same CourseId and positions 0, 1 and 2.

## Run the NUnit tests

Open **Test → Test Explorer → Run All** in Visual Studio or run `dotnet test WACourseCompass.sln`. The form tests use sample data and do not need a database.

## Data
- EF Core 10 Code First uses `ApplicationDbContext` and the migrations in `WACourseCompass/Migrations`. The setup script runs the migrations before importing the initial catalog. For an existing EF-managed database, run `dotnet tool restore` and `dotnet ef database update --project WACourseCompass` from the repository root. Never run the initial migration directly against a populated pre-EF database. Back it up, compare its schema with a fresh migration, and baseline it first.
- The app reads and writes courses, colleges, careers and strands in SQL Server. `WACourseCompass/App_Data/courses.json` is only the initial import source. Back up SQL Server to preserve later edits.
- Bookmarks are stored in the visitor's browser (local storage) and are not synced between browsers or devices.

---

# CHANGELOG
## CourseCompass V0.5
- Fixed the lag when searching: the filter was calling itself repeatedly, so every keystroke ran it thousands of times
- Search is faster: each card's searchable text is built once, and filtering waits a moment after typing stops
- The sidebar `Saved courses` link now switches to the saved view instantly, with a "Showing your saved courses" banner and a `Show all courses` button to leave it
- The sidebar highlight follows the view (Find a course or Saved courses)
- Added the `Arts and Design` and `Sports` strands to the strand filter, the add/edit dialog and the server's allowed strands
- Fixed editing courses that use the Arts and Design strand
- "Clear all" in Refine your search stays on one line
  
## CourseCompass V0.4
- Added `Hideable toggle` for the `Sidebar`
- Added `Bookmark/save course` and fixed where the save button in sidebar will showcase the list of saved courses
- Added `Summary` which will be shown at the course card and the `course description` is still in the course card page under summary
- Editor can edit summary
- fixed existing course details
- Added up to 50 courses in the course list 

## CourseCompass V0.3 (manual merge of dev-roleck and main [dev-james + dev-ryan])

- Combined the explorer UI from main [dev-james + dev-ryan] with the course MVC from dev-roleck
- One `Course` model with a `Degree` line, multiple strands and multiple colleges
- Courses that were duplicated across schools are now one course with several colleges
- Cards show careers under "Can lead to" and colleges under "Offered by"
- Whole card is clickable
- Home page, course page and browse page share one layout and design
- Course page lists career opportunities (US-03) and colleges (US-04)
- Editors can now edit a course (US-10), including the degree line ("Bachelor of Science in...")
- Add, edit and remove are saved on the server and require the Editor role
- `JsonCourseRepository` replaces `InMemoryCourseRepository`, saving to `App_Data/courses.json`
- Removed the Privacy page, the old navbar layout, `_CourseCard` and `site.css`

## CourseCompass V0.2 (user stories completed by James Paul)

### US-06 — Search courses

As a visitor, I want to search by my interest, career, or course keyword so I can find related courses.

Course search checks course names, colleges and universities, SHS strands, interest areas, descriptions, and related careers or keywords. Visitors can also narrow results by strand and interest area.

### US-08 — Add a course card

As an editor, I want to add a new course card to the list so visitors can see the newly added course.

Use **Add a course** above the course list. Enter the course name, school, strand, area of interest, description, and related careers or keywords. The new card appears in the catalog and can be searched, filtered, bookmarked, and removed.

### US-09 — Remove a course card

As an editor, I want to remove a course card from the list so outdated or duplicate course cards are no longer visible.

Use the **×** button on a course card to remove it from the list.

### Other catalog and interface updates

- Added sample courses tagged for GAS students, including Political Science, Environmental Science, Tourism Management, and Development Studies.
- Added sample programs from public universities in Manila, including PLM, PUP, PNU, EARIST, and TUP.
- Added strand and interest filters, bookmarks, alphabetical sorting, and responsive text sizing.
- At this version, additions, removals and bookmarks were stored in the browser's local storage.

## CourseCompass V0.1 (US-01 and US-02, dev-roleck)

**Controllers**
- added CourseController.cs

**Models**
- added Course.cs
- added CourseData.cs
- added temporary database: ICourseRepository and InMemoryCourseRepository

**Views**
- added Course folder (Course Browser + course card page)
- modified Home page
- added Shared/_CourseCard
- slightly modified _Layout.cshtml
- modified wwwroot/css/site.css
