# Daily Expense Tracker

A full-featured ASP.NET MVC application for tracking daily expenses with user authentication and category management.

## Features

### Authentication
- **User Registration**: Sign up with username, email, and password
- **User Login**: Secure login with password hashing (SHA256)
- **Session Management**: 30-minute session timeout with automatic logout

### Expense Management (Full CRUD)
- **Create**: Add new expenses with title, description, amount, date, and category
- **Read**: View all expenses in a clean, organized table
- **Update**: Edit existing expense details
- **Delete**: Remove expenses with confirmation

### Category Management
- **Pre-populated Categories**: 8 default categories created on signup:
  - Food & Dining
  - Transportation
  - Shopping
  - Entertainment
  - Bills & Utilities
  - Healthcare
  - Education
  - Others
- **Custom Categories**: Create, edit, and delete your own categories
- **Category Protection**: Cannot delete categories with existing expenses

### Filtering & Analytics
- **Filter by Category**: View expenses for specific categories
- **Date Range Filter**: Filter expenses by start and end date
- **Total Calculation**: Real-time calculation of total expenses based on filters
- **Category Statistics**: View expense count per category

## Technologies Used

- **Framework**: ASP.NET Core MVC 8.0
- **Database**: SQL Server (LocalDB)
- **ORM**: Entity Framework Core 8.0
- **Frontend**: Bootstrap 5, Responsive Design
- **Authentication**: Session-based with password hashing

## Database Schema

### Users Table
- Id (Primary Key)
- Username
- Email
- PasswordHash
- CreatedAt
- UpdatedAt

### Categories Table
- Id (Primary Key)
- Name
- UserId (Foreign Key)

### Expenses Table
- Id (Primary Key)
- Title
- Description
- Amount (Decimal 18,2)
- Date
- CategoryId (Foreign Key)
- UserId (Foreign Key)
- CreatedAt

## Getting Started

### Prerequisites
- .NET 8.0 SDK or later
- SQL Server LocalDB

### Running the Application

1. **Restore Dependencies**
   ```bash
   dotnet restore
   ```

2. **Update Database** (Already created, but if you need to recreate)
   ```bash
   dotnet ef database update
   ```

3. **Run the Application**
   ```bash
   dotnet run
   ```

4. **Access the Application**
   - Open your browser and navigate to `https://localhost:5001` or `http://localhost:5000`
   - You'll be redirected to the login page

### First Time Usage

1. Click "Sign up here" on the login page
2. Enter your username, email, and password (minimum 6 characters)
3. Click "Sign Up"
4. You'll be automatically logged in and redirected to the expense dashboard
5. 8 default categories will be created for your account

## Usage Guide

### Managing Expenses

1. **Add New Expense**
   - Click "Add New Expense" button
   - Fill in the expense details
   - Select a category
   - Click "Add Expense"

2. **Edit Expense**
   - Click "Edit" button on any expense row
   - Modify the details
   - Click "Update Expense"

3. **Delete Expense**
   - Click "Delete" button on any expense row
   - Review the expense details
   - Click "Delete Expense" to confirm

4. **Filter Expenses**
   - Use the filter panel at the top
   - Select category, start date, and/or end date
   - Click "Filter" to apply

### Managing Categories

1. Click "Manage Categories" button in the navigation
2. **Add Category**: Click "Add New Category" and enter a name
3. **Edit Category**: Click "Edit" on any category card
4. **Delete Category**: Click "Delete" (only if no expenses exist in that category)

## Security Features

- Password hashing using SHA256
- Anti-forgery token validation on all forms
- Session-based authentication
- User data isolation (users can only see their own data)
- Cascade delete prevention to maintain data integrity

## Connection String

The application uses SQL Server LocalDB by default:
```
Server=(localdb)\\MSSQLLocalDB;Database=ExpenseTrackerDb;Trusted_Connection=True;TrustServerCertificate=True;
```

To change the database, modify the connection string in `appsettings.json`.

## Future Enhancements

- Export expenses to CSV/Excel
- Monthly/Yearly expense reports with charts
- Budget tracking and alerts
- Recurring expense management
- Multi-currency support
- Receipt image uploads
- Email notifications
- Mobile responsive improvements
- Dark mode theme

## Project Structure

```
DailyExpensetracker/
├── Controllers/
│   ├── AuthController.cs       # Authentication logic
│   ├── CategoryController.cs   # Category CRUD operations
│   ├── ExpenseController.cs    # Expense CRUD operations
│   └── HomeController.cs       # Default home page
├── Data/
│   └── ApplicationDbContext.cs # EF Core DbContext
├── Models/
│   ├── User.cs                 # User entity
│   ├── Category.cs             # Category entity
│   ├── Expense.cs              # Expense entity
│   └── ErrorViewModel.cs       # Error view model
├── Views/
│   ├── Auth/                   # Login and Signup views
│   ├── Category/               # Category management views
│   ├── Expense/                # Expense CRUD views
│   └── Shared/                 # Shared layout and partials
├── Migrations/                 # EF Core migrations
└── wwwroot/                    # Static files (CSS, JS, images)
```

## License

This project is open source and available for personal and educational use.
