# CourseCompass | COMP 019 submission checklist

Based on the Final Project Grading Rubric, pages 1–3. This is a review of the local dev-james checkout and SQL Express data on December 18, 2026. It is not a grade.

## First demonstration to rehearse

Open Computer Science, sign in as an editor, change only its summary, then save. Reload the detail page and check the same ID in SSMS. Confirm that the original career, college and strand lists remain intact. Use a test database for this exercise.

The original limits excluded 95 long career lists, 13 college lists and 4 durations. These groups overlap. The updated editor accepts the imported lengths and uses one career per line to preserve commas in titles. Nine titles are shared by 18 records. An unchanged title is now allowed on edit. All 113 controller edits preserved the ordered lists on a separate test database. Repeat the browser demo before submission.

## Application · 70 points

| Criterion | Evidence in the project | What to finish and demonstrate |
|---|---|---|
| Database and CRUD · 20 | ApplicationDbContext, the InitialCourseCatalog migration and EfCourseRepository provide EF Core Code First and asynchronous SQL Server CRUD. A fresh migration and seed passed. The live database was baselined with identical data hashes. | Show the migration in dbo.__EFMigrationsHistory. Demonstrate create, read, update and delete with a test course. Refresh both the site and SSMS after each action. |
| MVC, OOP and SOLID · 15 | ICourseRepository is injected. Razor uses Tag Helpers. Editor posts have anti-forgery protection. CourseInput uses Data Annotations, and the controller checks ModelState. | Demonstrate field feedback and Post/Redirect/Get for form submissions. Current JavaScript reloads after a successful fetch. |
| Functionality and usability · 15 | Catalog and detail pages passed HTTP checks. The editor now supports the imported list lengths and shared titles. | Test invalid input, sign-in, sign-out, unauthorized writes, mobile layout, search, filtering and saved courses in the browser. |
| NUnit · 10 | WACourseCompass.Tests references the application. Seven NUnit tests cover title validation, duplicate colleges, strands, both career formats, career length and default duration. | Run the tests in Visual Studio Test Explorer and save evidence. The separate SQL regression checks are not part of this NUnit suite. |
| GitHub and UI · 10 | Branches and multiple commits exist. Bootstrap is linked in the shared layout. | Check public access to the submission branch while signed out. Verify that the SQL code and setup scripts are committed. Review desktop and narrow layouts. Keep generated outputs, backups and credentials out of commits. |

## Documentation · 30 points

| Criterion | Evidence to prepare |
|---|---|
| Overview and SDLC · 6 | Section I should identify CourseCompass, its student audience, objectives, proposed features, actual sprint roles and a timeline table with dates, owners and outcomes. Confirm responsibilities with the team. |
| Alignment · 14 | Match each original objective to its screen, workflow, expected outcome and evidence. Record limitations. Distinguish browser-local bookmarks from shared SQL data. |
| Conclusion · 6 | Section VII should compare each objective with actual results, state where the system runs and explain what the team learned. Local execution is verified. Public deployment has not been verified. |
| Format and integrity · 4 | Review the final PDF in Arial 11, single spacing and one-inch margins. Rewrite notes in the team's own voice and check every claim against the submitted version. |

## Evidence to capture

| Objective | Demonstration | Evidence |
|---|---|---|
| Discover a suitable program | Search for Computer Science, apply a strand filter and clear it. | Results before and after filtering |
| Evaluate a course | Open course 1 and compare its careers and colleges with SQL rows ordered by Position. | Detail page and matching result grids |
| Return to saved options | Bookmark a course and reload in the same browser. | Saved list after reload |
| Maintain the catalog | Deny a visitor write, sign in, add a test course, edit it, reload, delete it and sign out. | Authorization response and SQL rows after each action |
| Reproduce the build | Set up a clean checkout and an isolated SQL database. Run migrations and tests. | Migration history, build output and Test Explorer |
