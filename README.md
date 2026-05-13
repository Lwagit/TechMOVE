# TechMove System

## 📌 Overview
TechMove System is an ASP.NET Core MVC application designed to manage clients, contracts, and service requests in a structured enterprise workflow. It demonstrates key software engineering principles including database relationships, file handling, API integration, and business rule enforcement.
Unit Tested using NUnit

## 🚀 Features

### 👤 Client Management
- Create, view, edit, and delete clients
- Stores contact details and region information

### 📄 Contract Management
- Contracts linked to clients
- Upload and store signed PDF agreements
- Secure PDF download functionality
- Filter contracts by status and date range using LINQ

### 🧾 Service Request Management
- Linked to contracts
- Prevents creation if contract is Expired or On Hold
- Automatically calculates cost in ZAR using live exchange rates

### 🌐 API Integration
- Uses external currency API (USD → ZAR)
- Auto-calculates local cost during service request creation

## 🧱 Technologies Used
- ASP.NET Core MVC (.NET 9)
- Entity Framework Core
- SQL Server LocalDB
- Razor Views
- Bootstrap 5
- HttpClient
- LINQ

## 🔐 Business Rules
- Only active contracts can accept service requests
- Only PDF files allowed for contract uploads

## 📁 Project Structure
Controllers, Models, Views, Data, Services, and wwwroot/uploads

## ▶️ How to Run
1. Clone repository
2. Open in Visual Studio
3. Update connection string
4. Run migrations
5. Start application
