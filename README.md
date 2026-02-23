# 🎁 Chinese Auction System (מכירה סינית)

[![Angular](https://img.shields.io/badge/Angular-20-red?style=flat&logo=angular)](https://angular.io/)
[![.NET](https://img.shields.io/badge/.NET-8.0-purple?style=flat&logo=dotnet)](https://dotnet.microsoft.com/)
[![SQL Server](https://img.shields.io/badge/SQL_Server-2019+-blue?style=flat&logo=microsoft-sql-server)](https://www.microsoft.com/sql-server)
[![TypeScript](https://img.shields.io/badge/TypeScript-5.8-blue?style=flat&logo=typescript)](https://www.typescriptlang.org/)

A modern, full-stack web application for managing Chinese auctions (silent auctions) where participants purchase tickets for prizes and winners are randomly drawn. Built with cutting-edge technologies and designed for production-ready deployment.

---

## 📋 Table of Contents

- [Overview](#-overview)
- [Tech Stack](#-tech-stack)
- [Key Features](#-key-features)
- [System Architecture](#-system-architecture)
- [Getting Started](#-getting-started)
- [Screenshots](#-screenshots)
- [Project Structure](#-project-structure)
- [API Documentation](#-api-documentation)
- [Database Schema](#-database-schema)
- [Future Enhancements](#-future-enhancements)

---

## 🎯 Overview

The Chinese Auction System is a comprehensive web application designed to digitize and streamline the traditional Chinese auction process. The platform enables:

- **Customers** to browse gifts, purchase tickets, and track their entries
- **Donors** to contribute items to the auction
- **Administrators** to manage the entire auction lifecycle, from setup to winner selection

This project demonstrates enterprise-grade software development practices including RESTful API design, responsive UI/UX, secure authentication, and real-time data management.

---

## 🛠️ Tech Stack

### Frontend
- **Framework:** Angular 20 (Standalone Components Architecture)
- **Language:** TypeScript 5.8
- **UI Library:** PrimeNG with custom theming
- **State Management:** RxJS for reactive data flow
- **HTTP Client:** Angular HttpClient with interceptors
- **Routing:** Angular Router with lazy loading

### Backend
- **Framework:** ASP.NET Core 8.0 Web API
- **ORM:** Entity Framework Core
- **Database:** Microsoft SQL Server
- **Authentication:** JWT (JSON Web Tokens)
- **Architecture:** Clean Architecture with separated layers (Controllers, BLL, DAL)

### Development Tools
- **Version Control:** Git
- **Package Management:** npm (Frontend), NuGet (Backend)
- **API Testing:** Built-in HTTP files for endpoint testing

---

## ✨ Key Features

### 🎨 Customer Portal
- **Gift Catalog**: Browse available prizes with high-quality images
- **Advanced Filtering & Sorting**: Filter by category, price range, and donor; sort by various criteria
- **Smart Search**: Real-time search functionality across gift names and descriptions
- **Shopping Cart**: Add multiple tickets for different gifts with automatic price calculations
- **Responsive Design**: Fully optimized for desktop, tablet, and mobile devices
- **Purchase History**: View past transactions and ticket purchases

### 👨‍💼 Admin Dashboard
- **Sales Analytics**: Real-time statistics and revenue tracking
- **Gift Management**: CRUD operations for auction items
- **Donor Management**: Track and manage gift donors
- **Purchase Oversight**: View all customer transactions
- **Winner Selection**: 
  - Automated raffle system that randomly draws winners from purchased tickets
  - Stores results in the database for audit trails
  - Celebratory confetti animation upon winner announcement
  - Fair and transparent selection algorithm

### 🔐 Authentication & Security
- **Secure Login**: JWT-based authentication system
- **Role-Based Access Control**: Separate interfaces for customers and administrators
- **Protected Routes**: Client and server-side route guards
- **Token Management**: Automatic token refresh and expiration handling

### 📧 Communication
- **Email Service**: Automated email notifications for purchases and winner announcements
- **SMTP Integration**: Configured for production email delivery

---

## 🏗️ System Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                     Client Layer (Angular)                   │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐      │
│  │  Components  │  │   Services   │  │    Guards    │      │
│  └──────────────┘  └──────────────┘  └──────────────┘      │
└─────────────────────────────────────────────────────────────┘
                            │
                    HTTPS/REST API
                            │
┌─────────────────────────────────────────────────────────────┐
│                  API Layer (.NET Core)                       │
│  ┌──────────────────────────────────────────────────────┐   │
│  │                   Controllers                         │   │
│  └──────────────────────────────────────────────────────┘   │
│  ┌──────────────────────────────────────────────────────┐   │
│  │          Business Logic Layer (BLL)                  │   │
│  │  • CustomerService  • GiftService  • RaffleService   │   │
│  └──────────────────────────────────────────────────────┘   │
│  ┌──────────────────────────────────────────────────────┐   │
│  │          Data Access Layer (DAL)                     │   │
│  │  • Entity Framework Core  • Repository Pattern       │   │
│  └──────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────┘
                            │
                      Entity Framework
                            │
┌─────────────────────────────────────────────────────────────┐
│                   SQL Server Database                        │
│  • Customers  • Gifts  • Purchases  • Donors  • Winners     │
└─────────────────────────────────────────────────────────────┘
```

---

## 🚀 Getting Started

### Prerequisites

- **Node.js** (v18+ recommended)
- **npm** (v9+)
- **.NET SDK** 8.0 or higher
- **SQL Server** (2019+ or Express Edition)
- **Visual Studio Code** or **Visual Studio 2022**

### Installation & Setup

#### 1️⃣ Clone the Repository
```bash
git clone <repository-url>
cd "1פרויקט הגשה"
```

#### 2️⃣ Database Setup
```bash
# Update the connection string in appsettings.json
# Navigate to Backend/project/projact/projact/appsettings.json
# Modify the ConnectionStrings section to match your SQL Server instance

# Example:
"ConnectionStrings": {
  "home": "Server=localhost;Database=ChineseSaleDb;Trusted_Connection=True;TrustServerCertificate=True"
}

# Apply migrations
cd Backend/project/projact/projact
dotnet ef database update
```

#### 3️⃣ Backend Setup
```bash
cd Backend/project/projact/projact

# Restore NuGet packages
dotnet restore

# Build the project
dotnet build

# Run the API (will start on https://localhost:7xxx)
dotnet run
```

#### 4️⃣ Frontend Setup
```bash
cd Frontend/Chinese-sale

# Install dependencies
npm install

# Configure proxy (proxy.conf.json already configured)
# Start development server
npm start
```

The application will be available at `http://localhost:4200`

#### 5️⃣ Default Admin Credentials
```
Email: admin@example.com
Password: Admin123!
```
*(Change these in production)*

---

## 📸 Screenshots

### Gift Catalog
![Gift Catalog](docs/screenshots/catalog.png)
*Browse available gifts with filtering and sorting capabilities*

### Shopping Cart
![Shopping Cart](docs/screenshots/cart.png)
*Real-time cart calculations with ticket quantity management*

### Admin Dashboard
![Admin Dashboard](docs/screenshots/dashboard.png)
*Comprehensive sales statistics and management interface*

### Raffle Winner Animation
![Raffle Animation](docs/screenshots/raffle.png)
*Exciting confetti animation when drawing winners*

---

## 📁 Project Structure

```
├── Backend/
│   └── project/
│       └── projact/
│           └── projact/
│               ├── Controllers/         # API endpoints
│               ├── BLL/                 # Business logic services
│               ├── DAL/                 # Data access layer
│               ├── Models/              # Entity models
│               ├── Middleware/          # Custom middleware
│               ├── Migrations/          # EF Core migrations
│               └── Program.cs           # Application entry point
│
├── Frontend/
│   └── Chinese-sale/
│       ├── src/
│       │   └── app/
│       │       ├── components/          # Angular components
│       │       ├── services/            # HTTP & business services
│       │       ├── guards/              # Route guards
│       │       ├── models/              # TypeScript interfaces
│       │       └── interceptors/        # HTTP interceptors
│       ├── angular.json                 # Angular configuration
│       ├── proxy.conf.json              # Development proxy
│       └── package.json                 # Dependencies
│
└── README.md                            # This file
```

---

## 🔌 API Documentation

### Authentication Endpoints
```http
POST   /api/auth/login       # User login
POST   /api/auth/register    # New user registration
GET    /api/auth/profile     # Get current user profile
```

### Gift Management
```http
GET    /api/gift             # Get all gifts
GET    /api/gift/{id}        # Get gift by ID
POST   /api/gift             # Create new gift (Admin)
PUT    /api/gift/{id}        # Update gift (Admin)
DELETE /api/gift/{id}        # Delete gift (Admin)
```

### Purchase Operations
```http
GET    /api/purchases        # Get user purchases
POST   /api/purchases        # Create new purchase
GET    /api/purchases/{id}   # Get purchase details
```

### Admin Operations
```http
GET    /api/admin/statistics      # Dashboard statistics
GET    /api/admin/purchases       # All purchases
POST   /api/admin/draw-winners    # Execute raffle
GET    /api/admin/winners         # View drawn winners
```

For detailed request/response schemas, refer to the `.http` files in the project.

---

## 🗄️ Database Schema

### Core Tables
- **Customers**: User accounts and authentication
- **Gifts**: Auction items with details and pricing
- **Donors**: Gift contributors
- **Purchases**: Transaction records with ticket counts
- **Raffles**: Winner selection results

### Key Relationships
- One customer can have many purchases
- One gift can have many purchases
- One donor can contribute many gifts
- Purchases link customers to gifts with ticket quantities

---

## 🔮 Future Enhancements

- [ ] Real-time notifications using SignalR
- [ ] Payment gateway integration (Stripe/PayPal)
- [ ] Multi-language support (Hebrew/English)
- [ ] Advanced analytics dashboard with charts
- [ ] Mobile application (React Native/Flutter)
- [ ] Social media sharing for gifts
- [ ] QR code tickets for in-person events
- [ ] Automated bidding limits and tier pricing

---

## 👨‍💻 Developer

**Developed as a final project demonstrating:**
- Full-stack development capabilities
- Modern web architecture patterns
- Clean code principles
- Database design and optimization
- RESTful API design
- Responsive UI/UX implementation
- Security best practices

---

## 📄 License

This project is submitted as academic work and is intended for educational and portfolio purposes.

---

## 🙏 Acknowledgments

- Angular team for the robust framework
- Microsoft for .NET Core and Entity Framework
- PrimeNG for UI components
- The open-source community

---

<div align="center">

**Built with ❤️ and ☕**

*If you found this project interesting, please consider giving it a ⭐*

</div>
