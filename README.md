Here’s a clean **README.md** you can directly place in your project.
It explains **how to run the API using Visual Studio** and **using `dotnet run`**, based on the structure you showed in the screenshot.

---

# **EmployeeDetails.API – README**

## 📌 **Overview**

This project is a simple ASP.NET Core Web API for managing employee details.
It uses:

* Entity classes with data annotations for validation
* A JSON file (`EmployeeDetails.json`) as the data source
* A service layer to read and write employee data
* A controller to expose REST API endpoints

---

## 📁 **Project Structure**

```
EmployeeDetails.API/
│
├── Controllers/
│   └── EmployeeController.cs
│
├── Entities/
│   └── Employee.cs
│
├── Services/
│   ├── EmployeeJsonService.cs
│   └── EmployeeSchema.cs
│
├── Data/
│   └── EmployeeDetails.json
│
├── Program.cs
├── appsettings.json
└── EmployeeDetails.API.http
```

---

# 🚀 **How to Run the Project**

---

# **1️⃣ Run Using Visual Studio (Recommended)**

### ✔ Requirements

* Visual Studio 2022
* .NET 8 SDK installed

### ▶ Steps

1. **Open Visual Studio**
2. Click **File → Open → Project/Solution**
3. Select the folder **EmployeeDetails.API**
4. Visual Studio loads the solution
5. Make sure the startup project is:

   ```
   EmployeeDetails.API
   ```
6. At the top toolbar, select:

   ```
   Debug | Any CPU
   ```
7. Click **Start (▶)** or press **F5**
8. The API will launch and open **Swagger UI** automatically
   Example URL:

   ```
   https://localhost:7024/swagger
   ```

---

# **2️⃣ Run Using Dotnet CLI (`dotnet run`)**

### ✔ Requirements

* .NET 8 SDK installed
* Any code editor (VS Code, Notepad++, etc.)

### ▶ Steps

1. Open a terminal in your project folder:

   ```
   cd EmployeeDetails.API
   ```
2. Run the API:

   ```
   dotnet run
   ```
3. After the server starts, it will display:

   ```
   Now listening on: https://localhost:7024
   Now listening on: http://localhost:5039
   ```
4. Open your browser and go to:

   ```
   https://localhost:7024/swagger
   ```

   or

   ```
   http://localhost:5039/swagger
   ```

---

# 🧪 **Testing the API**

You can use:

* Swagger UI (auto-generated)
* Postman
* Thunder Client VS Code extension

### Example: **POST Employee**

```
POST /api/employees

{
  "name": "John Doe",
  "email": "john@example.com",
  "phone": "9876543210",
  "department": "Engineering"
}
```

### Validation Included:

* Name: Required, letters only
* Email: Required, valid email
* Phone: Exactly 10 digits
* Department: Required

---

# 📄 **EmployeeDetails.json**

All employee data is stored in:

```
Data/EmployeeDetails.json
```

Your service layer reads/writes to this file automatically.

---

# 👨‍💻 **Run in Development Mode**

If you want hot reload:

```
dotnet watch run
```

---

