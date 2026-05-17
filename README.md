# C# Application Portfolio

This repository contains a series of C# applications built to demonstrate proficiency in Object-Oriented Programming, WPF UI architecture, asynchronous web requests, and relational database management.

## Projects Included

### 1. Corporate IT Asset Tracker (WPF, SQLite)

A local enterprise dashboard for IT departments to manage hardware and software assignments.

- **Architecture:** Master-Detail UI pattern with a separated Data Access (Repository) layer.
- **Features:** Relational database mapping (Foreign Keys), live search filtering, and dynamic UI state management.
- **Tech Stack:** C#, WPF, XAML, System.Data.SQLite.

### 2. Employee Directory Portal (WPF, SQLite)

A desktop directory demonstrating secure, local database operations.

- **Features:** Parameterized SQL queries (preventing SQL injection), CRUD operations, and real-time DataGrid data binding.
- **Tech Stack:** C#, WPF, XAML, System.Data.SQLite.

### 3. Inventory Manager (WPF, JSON)

A lightweight utility tool managing product states and local data persistence.

- **Features:** Local file system I/O, JSON serialization/deserialization, and manual UI state handling via C# Code-Behind.
- **Tech Stack:** C#, WPF, XAML, System.Text.Json.

### 4. Game Dev AI Terminal (Console, REST API)

An asynchronous console tool that interfaces with external AI web services.

- **Features:** Secure environment variable management for API keys, `async/await` Task management, and complex JSON response parsing.
- **Tech Stack:** C#, .NET Console, Official Google GenAI SDK.

### 5. SyncHealth Triage Terminal (Console, REST API)

A medical triage console application demonstrating data persistence and external web requests.

- **Features:** Local file system I/O using JSON serialization, structured Object-Oriented class design, and asynchronous `HttpClient` requests to fetch remote data without blocking the main thread.
- **Tech Stack:** C#, .NET Console, System.Text.Json, System.Net.Http.

## Skills Demonstrated

- **Languages:** C#, SQL, XAML
- **Concepts:** Asynchronous Programming (`async/await`), Relational Database Design, UI Event Routing, REST API Integration, Secure Credential Management, and Data Serialization.
