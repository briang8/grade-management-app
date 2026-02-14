using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace StudentGradeManagement
{
    // Main form class for the Student Grade Management System
    public class MainForm : Form
    {
        // Dictionary stores student names (key) and grades (value)
        private Dictionary<string, int> studentGrades;

        // UI components
        private TextBox txtStudentName;
        private TextBox txtGrade;
        private Button btnAdd;
        private Button btnDisplay;
        private Button btnSearch;
        private Button btnAverage;
        private Button btnHighLow;
        private Button btnClear;
        private ListBox lstStudents;
        private TextBox txtResults;
        private Label lblTitle;
        private Label lblStudentName;
        private Label lblGrade;
        private Label lblStudentList;
        private Label lblResults;

        // Constructor - runs when form is created
        public MainForm()
        {
            studentGrades = new Dictionary<string, int>();
            InitializeComponents();
        }

        // Creates and configures all UI components
        private void InitializeComponents()
        {
            // Form Configuration
            this.Text = "Student Grade Management System";
            this.Size = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 9F);

            // Title Label
            lblTitle = new Label
            {
                Text = "STUDENT GRADE MANAGEMENT SYSTEM",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(41, 128, 185),
                Location = new Point(20, 20),
                Size = new Size(850, 35),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Student Name Label
            lblStudentName = new Label
            {
                Text = "Student Name:",
                Location = new Point(30, 80),
                Size = new Size(100, 25),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            // Student Name TextBox
            txtStudentName = new TextBox
            {
                Location = new Point(140, 80),
                Size = new Size(250, 25),
                Font = new Font("Segoe UI", 10F)
            };

            // Grade Label
            lblGrade = new Label
            {
                Text = "Grade (0-100):",
                Location = new Point(30, 120),
                Size = new Size(100, 25),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            // Grade TextBox
            txtGrade = new TextBox
            {
                Location = new Point(140, 120),
                Size = new Size(100, 25),
                Font = new Font("Segoe UI", 10F)
            };

            // Add Button
            btnAdd = new Button
            {
                Text = "Add Student",
                Location = new Point(30, 160),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += BtnAdd_Click;

            // Display All Button
            btnDisplay = new Button
            {
                Text = "Display All",
                Location = new Point(160, 160),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDisplay.FlatAppearance.BorderSize = 0;
            btnDisplay.Click += BtnDisplay_Click;

            // Search Button
            btnSearch = new Button
            {
                Text = "Search",
                Location = new Point(290, 160),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(155, 89, 182),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += BtnSearch_Click;

            // Average Button
            btnAverage = new Button
            {
                Text = "Calculate Average",
                Location = new Point(30, 205),
                Size = new Size(150, 35),
                BackColor = Color.FromArgb(230, 126, 34),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnAverage.FlatAppearance.BorderSize = 0;
            btnAverage.Click += BtnAverage_Click;

            // High/Low Button
            btnHighLow = new Button
            {
                Text = "Highest + Lowest",
                Location = new Point(190, 205),
                Size = new Size(150, 35),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnHighLow.FlatAppearance.BorderSize = 0;
            btnHighLow.Click += BtnHighLow_Click;

            // Clear Button
            btnClear = new Button
            {
                Text = "Clear Results",
                Location = new Point(350, 205),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(127, 140, 141),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Click += BtnClear_Click;

            // Student List Label
            lblStudentList = new Label
            {
                Text = "Student List:",
                Location = new Point(30, 260),
                Size = new Size(100, 25),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            // Students ListBox
            lstStudents = new ListBox
            {
                Location = new Point(30, 290),
                Size = new Size(400, 330),
                Font = new Font("Consolas", 9F),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Results Label
            lblResults = new Label
            {
                Text = "Results:",
                Location = new Point(460, 260),
                Size = new Size(100, 25),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            // Results TextBox
            txtResults = new TextBox
            {
                Location = new Point(460, 290),
                Size = new Size(400, 330),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true,
                Font = new Font("Consolas", 9F),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Add all controls to the form
            this.Controls.AddRange(new Control[] {
                lblTitle,
                lblStudentName, txtStudentName,
                lblGrade, txtGrade,
                btnAdd, btnDisplay, btnSearch, btnAverage, btnHighLow, btnClear,
                lblStudentList, lstStudents,
                lblResults, txtResults
            });
        }

        // Handles Add Student button click
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Get the student name from text box and remove extra spaces
                string name = txtStudentName.Text.Trim();

                // Check if name is empty
                if (string.IsNullOrWhiteSpace(name))
                {
                    ShowError("Student name cannot be empty.");
                    return;
                }

                // Check if student already exists
                if (studentGrades.ContainsKey(name))
                {
                    ShowError("Student '" + name + "' already exists in the system.");
                    return;
                }

                // Try to convert grade text to a number
                int grade;
                bool isValidNumber = int.TryParse(txtGrade.Text, out grade);

                if (!isValidNumber)
                {
                    ShowError("Grade must be a valid number.");
                    return;
                }

                // Check if grade is between 0 and 100
                if (grade < 0 || grade > 100)
                {
                    ShowError("Grade must be between 0 and 100.");
                    return;
                }

                // Add student to dictionary
                studentGrades.Add(name, grade);
                txtResults.Text = "Success: Student '" + name + "' with grade " + grade + " added successfully!";

                // Clear the input boxes
                txtStudentName.Clear();
                txtGrade.Clear();
                txtStudentName.Focus();

                // Update the student list on screen
                RefreshStudentList();
            }
            catch (Exception ex)
            {
                ShowError("An error occurred: " + ex.Message);
            }
        }

        // Handles Display All button click
        private void BtnDisplay_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if there are any students
                if (studentGrades.Count == 0)
                {
                    txtResults.Text = "No students in the system yet.\r\nPlease add students first.";
                    return;
                }

                // Refresh the student list
                RefreshStudentList();
                txtResults.Text = "Total Students: " + studentGrades.Count + "\r\n\r\nAll students are displayed in the list on the left.";
            }
            catch (Exception ex)
            {
                ShowError("An error occurred: " + ex.Message);
            }
        }

        // Handles Search button click
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if there are any students
                if (studentGrades.Count == 0)
                {
                    txtResults.Text = "No students in the system yet.\r\nPlease add students first.";
                    return;
                }

                // Get the search name from text box
                string searchName = txtStudentName.Text.Trim();

                // Check if search name is empty
                if (string.IsNullOrWhiteSpace(searchName))
                {
                    ShowError("Please enter a student name to search.");
                    return;
                }

                // Try to find the student in the dictionary
                int grade;
                bool found = studentGrades.TryGetValue(searchName, out grade);

                if (found)
                {
                    txtResults.Text = "Student Found!\r\n\r\nName:  " + searchName + "\r\nGrade: " + grade;
                }
                else
                {
                    txtResults.Text = "Student '" + searchName + "' not found in the system.\r\nPlease check the spelling and try again.";
                }
            }
            catch (Exception ex)
            {
                ShowError("An error occurred: " + ex.Message);
            }
        }

        // Handles Calculate Average button click
        private void BtnAverage_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if there are any students
                if (studentGrades.Count == 0)
                {
                    txtResults.Text = "No students in the system yet.\r\nCannot calculate average with no data.";
                    return;
                }

                // Calculate the sum of all grades
                double sum = 0;
                foreach (int grade in studentGrades.Values)
                {
                    sum = sum + grade;
                }

                // Calculate average by dividing sum by count
                double average = sum / studentGrades.Count;
                string performance = GetPerformanceLevel(average);

                // Build the result message
                string line = "----------------------------------------";
                txtResults.Text = "AVERAGE GRADE\r\n" + line + "\r\n";
                txtResults.Text = txtResults.Text + "Total Students: " + studentGrades.Count + "\r\n";
                txtResults.Text = txtResults.Text + "Average Grade:  " + average.ToString("F2") + "\r\n\r\n";
                txtResults.Text = txtResults.Text + "Class Performance: " + performance;
            }
            catch (Exception ex)
            {
                ShowError("Error calculating average: " + ex.Message);
            }
        }

        // Handles Highest & Lowest button click
        private void BtnHighLow_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if there are any students
                if (studentGrades.Count == 0)
                {
                    txtResults.Text = "No students in the system yet.\r\nCannot determine highest/lowest with no data.";
                    return;
                }

                // Find the highest grade by looping through all grades
                int highestGrade = 0;
                int lowestGrade = 100;

                foreach (int grade in studentGrades.Values)
                {
                    if (grade > highestGrade)
                    {
                        highestGrade = grade;
                    }
                    if (grade < lowestGrade)
                    {
                        lowestGrade = grade;
                    }
                }

                // Find students with highest grade
                string topStudents = "";
                foreach (KeyValuePair<string, int> student in studentGrades)
                {
                    if (student.Value == highestGrade)
                    {
                        if (topStudents != "")
                        {
                            topStudents = topStudents + ", ";
                        }
                        topStudents = topStudents + student.Key;
                    }
                }

                // Find students with lowest grade
                string bottomStudents = "";
                foreach (KeyValuePair<string, int> student in studentGrades)
                {
                    if (student.Value == lowestGrade)
                    {
                        if (bottomStudents != "")
                        {
                            bottomStudents = bottomStudents + ", ";
                        }
                        bottomStudents = bottomStudents + student.Key;
                    }
                }

                // Calculate the grade range
                int range = highestGrade - lowestGrade;

                // Build the result message
                string line = "----------------------------------------";
                txtResults.Text = "HIGHEST AND LOWEST GRADES\r\n" + line + "\r\n\r\n";
                txtResults.Text = txtResults.Text + "HIGHEST GRADE: " + highestGrade + "\r\n";
                txtResults.Text = txtResults.Text + "Student(s): " + topStudents + "\r\n\r\n";
                txtResults.Text = txtResults.Text + "LOWEST GRADE: " + lowestGrade + "\r\n";
                txtResults.Text = txtResults.Text + "Student(s): " + bottomStudents + "\r\n\r\n";
                txtResults.Text = txtResults.Text + "Grade Range: " + range + " points";
            }
            catch (Exception ex)
            {
                ShowError("Error finding highest/lowest grades: " + ex.Message);
            }
        }

        // Handles Clear button click
        private void BtnClear_Click(object sender, EventArgs e)
        {
            try
            {
                // Clear all text boxes
                txtStudentName.Clear();
                txtGrade.Clear();
                txtResults.Clear();
                txtStudentName.Focus();
            }
            catch (Exception ex)
            {
                ShowError("Error clearing fields: " + ex.Message);
            }
        }

        // Updates the student list box with all students
        private void RefreshStudentList()
        {
            try
            {
                // Clear the list box
                lstStudents.Items.Clear();

                // Check if there are any students
                if (studentGrades.Count == 0)
                {
                    lstStudents.Items.Add("No students yet.");
                    return;
                }

                // Add header
                lstStudents.Items.Add("Student Name              Grade");
                lstStudents.Items.Add("----------------------------------------");

                // Add each student to the list (sorted alphabetically)
                List<string> sortedNames = new List<string>(studentGrades.Keys);
                sortedNames.Sort();

                foreach (string name in sortedNames)
                {
                    int grade = studentGrades[name];
                    string line = name.PadRight(25) + " " + grade;
                    lstStudents.Items.Add(line);
                }
            }
            catch (Exception ex)
            {
                ShowError("Error refreshing list: " + ex.Message);
            }
        }

        // Returns performance level based on average grade
        private string GetPerformanceLevel(double average)
        {
            if (average >= 90)
            {
                return "Excellent!";
            }
            else if (average >= 80)
            {
                return "Very Good!";
            }
            else if (average >= 70)
            {
                return "Good";
            }
            else if (average >= 60)
            {
                return "Satisfactory";
            }
            else
            {
                return "Needs Improvement";
            }
        }

        // Displays error messages in the results box
        private void ShowError(string message)
        {
            txtResults.Text = "Error: " + message;
        }
    }

    // Main program class - entry point for the application
    class Program
    {
        [STAThread]
        static void Main()
        {
            // Enable visual styles for better appearance
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Create and run the main form
            Application.Run(new MainForm());
        }
    }
}