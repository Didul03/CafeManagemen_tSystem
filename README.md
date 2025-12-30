# Coffee Shop Management System


## Overview
This project is a standalone Windows desktop application designed to streamline operations in small-scale coffee shops. It addresses common challenges like manual order recording, inaccurate billing, and lack of sales tracking by providing an automated, user-friendly system. Built using C# (.NET Framework) for the frontend and MySQL (via XAMPP) for the backend, it operates offline, making it ideal for local cafés without internet dependency or high costs.

The system supports two user roles:
- **Admin**: Full access to manage menu items (CRUD operations) and place orders.
- **Guest**: Limited to placing orders only.

This was developed as part of the Level 01 ICT Project (ITE1942) for the Bachelor of Information Technology (External Degree) at the University of Moratuwa by MPGDN Wijeweera (E2245113).

## Features
- **Secure Login**: Role-based authentication for Admin and Guest users.
- **Menu Management (Admin Only)**:
  - Add new items with name, category, and price.
  - Update existing items.
  - Delete unwanted items.
  - View all items in a dynamic grid.
- **Order Placement and Billing**:
  - Select items from the menu.
  - Automatic total calculation.
  - Generate and save bills with summaries.
  - Confirmation messages and reset functionality.
- **Database Integration**: Uses a simple MySQL schema for storing menu items, orders, and bills.
- **Offline Operation**: No internet required; runs locally via XAMPP.
- **Usability**: Intuitive interface with validation, error handling, and minimal training needed.
- **Reporting**: Basic sales tracking for daily income and item popularity (expandable in future versions).

## Technologies Used
- **Frontend**: C# with .NET Framework (Windows Forms)
- **Backend**: MySQL Database (managed via phpMyAdmin/XAMPP)
- **IDE**: Visual Studio 2022
- **Other**: MySql.Data.MySqlClient for database connectivity
- **Operating System**: Windows 10 or higher

## Installation
1. **Prerequisites**:
   - Install Visual Studio 2022 (Community Edition is fine).
   - Install XAMPP (includes Apache and MySQL).
   - Ensure .NET Framework is enabled.

2. **Setup Database**:
   - Start XAMPP and open phpMyAdmin.
   - Create a new database (e.g., `cafe_db`).
   - Run the following SQL to create the `items` table:
     ```sql
     CREATE TABLE items (
         item_id INT AUTO_INCREMENT PRIMARY KEY,
         name VARCHAR(100) NOT NULL,
         category VARCHAR(50) NOT NULL,
         price DECIMAL(10,2) NOT NULL
     );
