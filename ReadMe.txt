ITS Registration System 

Project Overview
The ITS Registration System is a web application built using 
ASP.NET Core MVC designed for Mumineen to enter and manage 
personal information including ITS ID, Name, Age, Gender,
Mobile Number, Email Address, Marital Status, and Address. 
The application stores this data securely in an MS SQL Server database.

Technologies Used-

Backend: ASP.NET Core MVC (.NET 8) in C#
Frontend: HTML5, CSS3, Bootstrap 5, JavaScript, jQuery
Database: Microsoft SQL Server (2019 or above)
Entity Framework Core for ORM and migrations

Prerequisites-

.NET 8 SDK installed
Microsoft SQL Server (Express or full) with LocalDB or SQL Express instance
SQL Server Management Studio (SSMS) recommended for database management
IDE: Visual Studio Code or Visual Studio 2022 or later

Clone or Download the Project-
git clone [repository_url]
cd ITSRegistrationSystem

Configure the Database-
Ensure SQL Server LocalDB or SQL Express is installed and running.
Create a database named ITSRegistrationDB.
Alternatively, you can let EF Core create and migrate the database automatically.

Start the Project -
Command 1 - dotnet build
Command 2 - dotnet run