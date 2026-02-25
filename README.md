# Famous Quote Quiz

## Tech Stack
- ASP.NET Core (.NET 6)
- Blazor Server
- Entity Framework Core 6
- SQL Server LocalDB

## Features

### Part 1 – Quiz
- Main quiz page with two modes:
  - Binary (Yes/No)
  - Multiple Choice
- Settings page to switch quiz mode
- After answering:
  - Shows correct/incorrect message
  - Hides options
  - Displays correct author
  - Allows loading next question

### Part 2 – Admin
- User management:
  - Create, update, disable/enable, delete users
  - Filtering, sorting, paging
- Quote management:
  - Create, update, delete quotes
  - Filtering, sorting, paging
- Achievements:
  - Review user answers
  - Filtering by user, mode, correctness, date
  - Sorting and paging

## Database
- SQL Server LocalDB
- Database name: FamousQuoteQuiz
- A full database backup is included in `/Database/FamousQuoteQuiz.bak`

### Database Restore
1. Open SQL Server Management Studio
2. Connect to `(localdb)\MSSQLLocalDB`
3. Right-click **Databases → Restore Database**
4. Select `Database/FamousQuoteQuiz.bak`
5. Restore

## Run Instructions
1. Restore the database (or run EF migrations)
2. Set startup project: `FamousQuoteQuiz.Web`
3. Run the application