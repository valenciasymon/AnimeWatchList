# Anime Watch List

A console-based Anime Watch List application built with C#, SQL Server, and BCrypt password hashing.

## Features

* User Registration
* User Login Authentication
* BCrypt Password Hashing
* Add Anime
* View Anime List
* Search Anime
* Favorite Anime
* Delete Anime
* Input Validation
* SQL Server Database Integration

---

# Technologies Used

* C#
* .NET
* SQL Server Express
* Microsoft.Data.SqlClient
* BCrypt.Net

---

# Database Structure

## Users Table

| Column   | Type    |
| -------- | ------- |
| id       | int     |
| username | varchar |
| email    | varchar |
| password | varchar |

## Animes Table

| Column     | Type    |
| ---------- | ------- |
| id         | int     |
| user_id    | int     |
| title      | varchar |
| genre      | varchar |
| episodes   | int     |
| rating     | float   |
| isfavorite | bit     |

---

# Features Overview

## Authentication

* Users can register accounts.
* Passwords are securely hashed using BCrypt.
* Users can log in using email and password.

## Anime Management

Users can:

* Add anime entries
* View their anime list
* Search anime by title
* Favorite anime
* Delete anime

Each anime entry belongs only to the logged-in user.

---

# SQL Concepts Used

* SELECT
* INSERT
* UPDATE
* DELETE
* WHERE
* UNIQUE Constraint
* DEFAULT Constraint
* Foreign Keys
* Parameterized Queries

---

# Learning Highlights

This project was built to practice:

* CRUD Operations
* Authentication Flow
* SQL Server Integration
* Relational Database Design
* Exception Handling
* Console Application Flow
* User Input Validation

---

# Setup

## Requirements

* Visual Studio
* SQL Server Express
* SQL Server Management Studio (SSMS)

## NuGet Packages

Install:

* Microsoft.Data.SqlClient
* BCrypt.Net-Next

---

# Run the Project

1. Clone the repository
2. Open the solution in Visual Studio
3. Configure SQL Server connection string if needed
4. Run the SQL tables/scripts
5. Start the application

---

# Author

Backend learning project created by valenciasymon / using C# and SQL Server.
