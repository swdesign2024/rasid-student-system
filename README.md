# 📊 Rasid - Academic Performance & Student Monitoring System

[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-v4.5.2-blue.svg)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-WinForms-green.svg)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![Database](https://img.shields.io/badge/Database-SQL%20Server%20%2F%20LocalDB-orange.svg)](https://www.microsoft.com/en-us/sql-server/)
[![License](https://img.shields.io/badge/License-MIT-purple.svg)](LICENSE)

**Rasid (راصد)** is an integrated desktop application built with C# Windows Forms and Microsoft SQL Server, designed to efficiently monitor, analyze, and report student academic performance across various educational stages.

---

## 🚀 Key Features

- **🔐 Asynchronous & Dynamic Authentication**: Smart auto-detection for local SQL Server instances (`SQLEXPRESS`, `LocalDB`) and non-blocking asynchronous login authentication (`async/await`) preventing UI freezes.
- **👥 Comprehensive User & Role Management**: Multi-tier user authorization system (Administrator vs. Standard User) with granular control over user creation, modification, and deletion.
- **🎓 Student Management & Grade Level Tracking**: Track students across multiple educational tiers (*Elementary, Basic, Preparatory, Secondary*) with real-time search filtering and status badges.
- **📚 Course & Grade Analytics**: Manage academic subjects, assign credit hours, input student marks, and auto-calculate performance indicators.
- **📈 Interactive Data Visualization & Reports**: Real-time charts (Pie, Bar, Line) powered by `System.Windows.Forms.DataVisualization.Charting` alongside exportable text-based analytical reports.
- **🔍 Modern & Intuitive UI/UX**: Custom RTL-ready dashboard layout, smooth sidebar navigation, custom typography (*Cairo Font*), and dynamic search capabilities.

---

## 🛠️ Tech Stack & Architecture

- **Language**: C# (.NET Framework 4.5.2)
- **GUI Framework**: Windows Forms (WinForms) with custom UI controls (`BaseForm`, `CTextBox`, `CDataGridView`, etc.)
- **Database Engine**: Microsoft SQL Server / LocalDB (`RasidDB.mdf`)
- **Data Access Layer**: ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataAdapter`, `SqlDataReader`)
- **Data Visualization**: `System.Windows.Forms.DataVisualization.Charting`
- **Architecture Pattern**: MVC Design Pattern (`Models`, `Views`, `Controlles`)

---

## 🖼️ Screenshots Showcase

| Screen | Preview | Description |
| :--- | :---: | :--- |
| **Splash Screen** | <img src="Screenshots/Splash_Screen.png" width="380" alt="Splash Screen"/> | Elegant initial loading screen initializing application services and database connections. |
| **Login Screen** | <img src="Screenshots/Login_Screen.png" width="380" alt="Login Screen"/> | Asynchronous, secure authentication interface with password visibility toggling. |
| **Dashboard** | <img src="Screenshots/Dashborad_Screen.png" width="380" alt="Dashboard Screen"/> | Central administrative hub with smooth sidebar navigation and quick access modules. |
| **Analytics & Reports** | <img src="Screenshots/Report_Screen.png" width="380" alt="Report Screen"/> | Dynamic charts and automated academic performance reports with file export functionality. |

---

## ⚡ Getting Started & Quick Start Guide

### Prerequisites
Before running the application, ensure your environment meets the following requirements:
- **Windows OS** (Windows 7 / 8 / 10 / 11)
- **.NET Framework 4.5.2** or higher
- **SQL Server Express** or **SQL Server LocalDB** (e.g., `.\SQLEXPRESS` or `(LocalDB)\MSSQLLocalDB`)

---

### 🏃 How to Run the Application

#### Option 1: Standalone Executable (Direct Run)
1. Navigate to the output directory:
   ```bash
   Rasid/bin/Debug/
   ```
2. Launch **`Rasid.exe`** directly.

#### Option 2: Open and Run via Visual Studio
1. Clone or download the repository to your local directory.
2. Open **`Rasid.sln`** in Visual Studio (2015 or newer).
3. Select **Debug | Any CPU** build configuration.
4. Press **F5** or click **Start** to run the project.

---

### 🔑 Default Login Credentials

Use the following default accounts to test sign-in functionality:

| Username | Password | Role / Privileges |
| :--- | :--- | :--- |
| `Admin` | `12345` | **Administrator** |
| `صلاح محمد` | `9500h` | **Standard User** |
| `خالد عبدالوهاب` | `1500g` | **Standard User** |

---

## 📜 License

This project is open-source and available under the [MIT License](LICENSE).
