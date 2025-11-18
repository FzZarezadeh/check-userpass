![Login App Icon](https://copilot.microsoft.com/th/id/BCO.c065fe54-4cbe-4132-b8f9-63f753335be1.png)

🔐 Simple Login Form App

A basic Windows Forms application built in C# that demonstrates user login validation using textboxes and error handling. This project is ideal for beginners learning form events, conditional logic, and UI feedback in desktop applications.

---

📦 Features

- Username & Password Input:
  - Two textboxes for entering credentials.
  - Login button triggers validation logic.

- Validation Logic:
  - Accepts only one valid combination:  
    Username: admin  
    Password: 1234
  - Displays a welcome message on successful login.
  - Shows error messages using ErrorProvider for incorrect inputs.

- User Feedback:
  - Real-time error display for invalid username or password.
  - Clears errors automatically on successful login.

---

🛠 Technologies Used

- Language: C#
- Framework: .NET Framework (Windows Forms)
- IDE: Visual Studio
- UI Components: TextBox, Button, MessageBox, ErrorProvider

---

🚀 How to Run

1. Clone or download the repository.
2. Open the solution in Visual Studio.
3. Build and run the project.
4. Enter credentials and click "Login":
   - If correct → Welcome message.
   - If incorrect → Error messages appear next to the fields.

---

📁 Project Structure

`
LoginForm/
├── Form1.cs         // Main form with login logic
├── Program.cs       // Entry point of the application
├── Form1.Designer.cs // UI layout and controls
`

---

💡 Educational Value

This project is perfect for learning:

- Event-driven programming in Windows Forms.
- Basic authentication logic.
- Using ErrorProvider for UI validation.
- Structuring small desktop applications.
