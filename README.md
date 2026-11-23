# CourseCompass

CourseCompass helps students explore college courses by strand, area of interest, school, career path, and keywords.

## User stories completed by James Paul

### US-06 — Search courses

As a visitor, I want to search by my interest, career, or course keyword so I can find related courses.

Course search checks course names, colleges and universities, SHS strands, interest areas, descriptions, and related careers or keywords. Visitors can also narrow results by strand and interest area.

### US-08 — Add a course card

As an editor, I want to add a new course card to the list so visitors can see the newly added course.

Use **Add a course** above the course list. Enter the course name, school, strand, area of interest, description, and related careers or keywords. The new card appears in the catalog and can be searched, filtered, bookmarked, and removed.

### US-09 — Remove a course card

As an editor, I want to remove a course card from the list so outdated or duplicate course cards are no longer visible.

Use the **×** button on a course card to remove it from the list.

## Other catalog and interface updates

- Added sample courses tagged for GAS students, including Political Science, Environmental Science, Tourism Management, and Development Studies.
- Added sample programs from public universities in Manila, including PLM, PUP, PNU, EARIST, and TUP.
- Added strand and interest filters, bookmarks, alphabetical sorting, and responsive text sizing.

## Run the project

Open `WACourseCompass.sln` in Visual Studio and run the project with **F5** or **Ctrl+F5**. You can also run it from the project folder with:

```powershell
dotnet run --project WACourseCompass/WACourseCompass.csproj
```

Course additions, removals, and bookmarks are stored in the current browser's local storage. They are not synced between browsers or devices.
====================================================================================================================================================
# CourseCompass V0.2 (finished US-01)(dev-roleck)
### Changes:
**Controllers**
- added CourseController.cs

**Models**
- added Course.cs
- added CourseData.cs
- added temporary database, ICourseREpository & InMemoryCourseRepository

**Views**
- added Course Folder(Course Browser + CourseCards page)
- modified Home page
- added Shared/_CourseCard 
- slightly modified _Layout.cshtml
- modified wwwroot/css/site.css
