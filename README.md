# BookVerse – Online Bookstore E-Commerce Website

## Project Overview
BookVerse is an online bookstore e-commerce web application developed using ASP.NET Core MVC and C#. It allows customers to browse books, search for books, add books to their shopping cart, and place orders using Cash on Delivery (COD).

Administrators can manage books, categories, and customer orders through an admin dashboard.

## Key Features

### Customer Features
- User registration and login.
- Browse available books and categories.
- Search books by title and author.
- Filter books by category.
- Sort books by price and title.
- View book details and prices.
- Add books to shopping cart.
- Increase, decrease, and remove cart items.
- Checkout and place orders.
- Cash on Delivery payment method.
- View order history and order details.

### Admin Features
- Admin authentication and role-based access.
- Admin dashboard.
- Add, edit, and delete books.
- Manage book categories.
- Manage customer orders.
- Update order delivery status.
- Manage book stock information.

## Technologies Used
- ASP.NET Core MVC
- C#
- .NET 10
- Entity Framework Core
- SQL Server
- HTML5
- CSS3
- JavaScript
- Bootstrap
- Visual Studio 2026
- Git and GitHub

## Database
The project uses SQL Server with Entity Framework Core Code First migrations.

Main database entities include:
- Users
- Books
- Categories
- CartItems
- Orders
- OrderItems

## Payment Method
Cash on Delivery (COD).

## Currency
Pakistani Rupees (PKR).

## Installation and Setup

1. Clone or download this repository.
2. Open `BookVerse.slnx` in Visual Studio.
3. Ensure SQL Server is installed and running.
4. Configure the database connection string in `appsettings.json`.
5. Open Package Manager Console and run:

```powershell
Update-Database
```

6. Build the solution.
7. Run the project using Visual Studio.

## Project Purpose
This project was developed as a university semester project to demonstrate practical implementation of e-commerce functionality, database management, authentication, authorization, and web application development using ASP.NET Core MVC.

## Developer
Developed as a university semester project.
