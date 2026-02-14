# Student Grade Management System

This is a simple and clean Windows Forms application for managing student records and grades. Built with C# .NET, this application allows you to track student names and grades, calculate averages, and identify highest and lowest performers.

## What This App Does

This application helps you manage student grades in a straightforward way. You can:

- **Add Students**: Enter student names and their grades (0-100)
- **View All Students**: See a complete list of all students with their grades
- **Search**: Quickly find a specific student's grade by name
- **Calculate Average**: Get the class average and performance level
- **Find Best and Worst Perfomers**: Identify who has the highest and lowest grades in the class

The app validates all your inputs to make sure grades are within range and prevents you from adding duplicate student names.

## How to Run

### Prerequisites
- Windows 10 or later
- .NET 10.0 SDK installed on your computer (you can download it from [Microsoft's website](https://dotnet.microsoft.com/))

### Running the Application

1. **Clone or Download** this repository to your computer

2. **Open a terminal** (Command Prompt or PowerShell) and navigate to the project folder:
   ```
   cd path\to\grade-management-app
   ```

3. **Build and Run** the application:
   ```
   dotnet run
   ```

   The Windows Forms application will launch automatically.

### Using the Application

Once the app opens, you'll see a clean interface with:

- **Input Fields**: Enter student name and grade at the top
- **Action Buttons**: Six buttons for different operations
  - Add Student - adds the student to the system
  - Display All - refreshes the student list
  - Search - finds a specific student (enter name first)
  - Calculate Average - shows class statistics
  - Highest & Lowest - displays best and worst grades
  - Clear Results - clears the results panel
- **Student List**: Shows all students sorted alphabetically
- **Results Panel**: Displays output from your operations

## Technical Details

- **Language**: C# with .NET 10.0
- **UI Framework**: Windows Forms
- **Data Storage**: Dictionary<string, int> (in-memory storage)
- **LINQ**: Used for calculations (Average, Max, Min)
- **Error Handling**: Comprehensive validation and exception handling

## Features Highlights

- Clean user interface with color-coded buttons
- Real-time input validation
- Alphabetically sorted student display
- Performance level indicators for averages
- Grade range calculations
- Duplicate name prevention
- Empty state handling

## Notes

- All data is stored in memory, so it will be lost when you close the application
- Student names are case-sensitive
- Grades must be integers between 0 and 100
- Each student name must be unique
