# 🍌 BananaChatApp

A secure, real-time chat application built with ASP.NET Core Web API and .NET Console Application. This project demonstrates modern .NET development practices including authentication, encryption, real-time communication, and clean architecture.

## 🎯 Project Overview

BananaChatApp is a learning-focused chat system that provides:
- **Secure User Authentication** with email-based OTP verification
- **Real-time Messaging** using SignalR
- **Friend Management System** with mutual acceptance
- **End-to-End Encryption** for message security
- **Console-based Frontend** for easy testing and learning

## 🏗️ Architecture

```
BananaChatApp/
├── BananaChat.API/          # ASP.NET Core Web API (Backend)
│   ├── Models/              # Entity Framework models
│   ├── Services/            # Business logic
│   ├── Repositories/        # Data access layer
│   ├── DTOs/               # Data transfer objects
│   ├── Validators/         # Input validation
│   └── Hubs/               # SignalR hubs
├── BananaChatConsole/       # .NET Console App (Frontend)
└── Documentation/           # Project documentation
```

## ✨ Features

### 🔐 Authentication System
- User registration with username, email, and password
- SHA-256 password hashing for security
- Email-based OTP verification (6-digit, 5-minute expiration)
- Online/offline status tracking

### 🧑‍🤝‍🧑 Friend Management
- Send and receive friend requests
- Accept or reject friend requests
- View pending requests and friend list
- Mutual friendship requirement for messaging

### 💬 Real-Time Chat
- SignalR-powered real-time messaging
- Friend-only messaging restriction
- AES encryption for message content
- Message history persistence

### 🛡️ Security Features
- SHA-256 password hashing
- AES message encryption
- Input validation and sanitization
- Comprehensive error handling

## 🚀 Technology Stack

### Backend
- **Framework**: ASP.NET Core 8.0
- **API Style**: Minimal APIs
- **Database**: SQL Server with Entity Framework Core
- **Real-time**: SignalR
- **Logging**: Serilog
- **Validation**: FluentValidation
- **Email**: MailKit

### Frontend
- **Framework**: .NET 8.0 Console Application
- **HTTP Client**: HttpClient for API communication
- **Real-time**: SignalR .NET Client

## 📋 Prerequisites

- .NET 8.0 SDK
- SQL Server (LocalDB, Express, or Developer edition)
- Visual Studio 2022 or VS Code
- SMTP email provider (Gmail, Outlook, etc.)

## 🛠️ Setup Instructions

### 1. Clone the Repository
```bash
git clone https://github.com/yourusername/BananaChatApp.git
cd BananaChatApp
```

### 2. Database Setup
- Install SQL Server
- Update connection string in `BananaChat.API/appsettings.json`
- Run Entity Framework migrations

### 3. Email Configuration
- Configure SMTP settings in `appsettings.json`
- Set up email provider credentials

### 4. Build and Run
```bash
# Build the solution
dotnet build

# Run the API
cd BananaChat.API
dotnet run

# Run the console client (in another terminal)
cd BananaChatConsole
dotnet run
```

## 📚 Learning Objectives

This project is designed to help developers learn:

1. **Custom Authentication** without ASP.NET Identity
2. **Email Integration** with SMTP providers
3. **Real-time Communication** using SignalR
4. **Data Encryption** with AES
5. **Clean Architecture** with Minimal APIs
6. **Entity Framework Core** with SQL Server
7. **Console Application Development**
8. **Security Best Practices**

## 🗂️ Project Structure

### Database Schema
- **Users**: User accounts and authentication
- **FriendRequests**: Friend request management
- **Friends**: Mutual friendship relationships
- **Messages**: Encrypted chat messages

### API Endpoints
- `POST /api/auth/register` - User registration
- `POST /api/auth/login` - User login
- `POST /api/auth/verify-otp` - OTP verification
- `GET /api/friends` - Get friend list
- `POST /api/friends/request` - Send friend request
- `PUT /api/friends/request/{id}` - Accept/reject friend request
- `GET /api/messages/{friendId}` - Get message history

## 🔧 Development Phases

1. **Phase 1**: Basic API structure and user authentication ✅
2. **Phase 2**: Friend management system
3. **Phase 3**: Real-time messaging with SignalR
4. **Phase 4**: Message encryption and security
5. **Phase 5**: Console client implementation
6. **Phase 6**: Testing and refinement

## 🤝 Contributing

This is a learning project. Feel free to:
- Fork the repository
- Create feature branches
- Submit pull requests
- Report issues
- Suggest improvements

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- ASP.NET Core team for the excellent framework
- SignalR team for real-time communication capabilities
- Entity Framework team for the ORM
- Serilog team for structured logging

---

**Happy Coding! 🍌💬**