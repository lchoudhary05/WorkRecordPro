# WorkRecord Pro

A comprehensive employment tracking application designed specifically for OPT students and visa holders to maintain detailed records of their work history, timesheets, and paystubs for future reference and USCIS compliance.

## 🎯 Purpose

This application helps users maintain organized employment records, which is crucial for:

- OPT students maintaining compliance with USCIS requirements
- Visa holders keeping detailed work history
- Financial planning and tax preparation
- Future employment verification

## ✨ Key Features

### 1. User Authentication

- Secure login/logout functionality
- User registration with email verification
- Password reset capabilities

### 2. Employment Timeline

- Hierarchical view of employment history
- Track offer letters, start/end dates
- Organize timesheets and paystubs by employer
- Clickable links to view PDFs and documents

### 3. Document Management

- Upload timesheets and paystubs
- PDF viewer integration
- Secure cloud storage

### 4. Timesheet Management

- Template-based timesheet creation
- Email integration for manager approval
- Digital signature workflow
- Automatic email notifications

### 5. EAD Tracking

- Upload and track EAD documents
- Status monitoring
- Expiration date notifications

## 🛠 Tech Stack

### Frontend

- **React 18** with TypeScript
- **Next.js 14** for SSR/SSG
- **Tailwind CSS** for styling
- **React Query** for state management
- **React Hook Form** for form handling
- **Framer Motion** for animations

### Backend

- **.NET 8 Web API**
- **Entity Framework Core** with PostgreSQL
- **JWT Authentication**
- **SignalR** for real-time updates
- **AutoMapper** for DTOs

### Database

- **PostgreSQL** for primary data
- **Azure Blob Storage** for file storage

### Additional Services

- **SendGrid** for email services
- **DocuSign API** for digital signatures
- **Azure** for hosting and services

## 📁 Project Structure

```
WorkRecordPro/
├── frontend/                 # React Next.js application
│   ├── src/
│   │   ├── components/      # Reusable UI components
│   │   ├── pages/          # Next.js pages
│   │   ├── hooks/          # Custom React hooks
│   │   ├── services/       # API services
│   │   ├── types/          # TypeScript type definitions
│   │   └── utils/          # Utility functions
│   ├── public/             # Static assets
│   └── package.json
├── backend/                 # .NET Web API
│   ├── WorkRecordPro.API/  # Main API project
│   ├── WorkRecordPro.Core/ # Business logic
│   ├── WorkRecordPro.Infrastructure/ # Data access
│   └── WorkRecordPro.Shared/ # Shared models
├── database/               # Database scripts and migrations
└── docs/                  # Documentation
```

## 🚀 Getting Started

### Prerequisites

- Node.js 18+
- .NET 8 SDK
- PostgreSQL 14+

### Quick Start

1. **Clone the repository**

   ```bash
   git clone <repository-url>
   cd WorkRecordPro
   ```

2. **Set up the backend**

   ```bash
   cd backend
   dotnet restore
   dotnet build
   # Update connection string in appsettings.json
   dotnet run --project WorkRecordPro.API
   ```

3. **Set up the frontend**

   ```bash
   cd frontend
   npm install
   # Create .env.local with NEXT_PUBLIC_API_URL=http://localhost:5000/api
   npm run dev
   ```

4. **Access the application**
   - Frontend: http://localhost:3000
   - Backend API: http://localhost:5000
   - API Documentation: http://localhost:5000/swagger

### Detailed Setup

See the individual setup guides:

- [Backend Setup](backend/SETUP.md)
- [Frontend Setup](frontend/SETUP.md)

## 📋 Development Roadmap

### Phase 1: Core Foundation

- [x] Project setup and structure
- [x] User authentication system
- [x] Basic UI components
- [x] Database schema design

### Phase 2: Core Features

- [ ] Employment timeline
- [ ] Document upload system
- [ ] PDF viewer integration
- [ ] Basic timesheet management

### Phase 3: Advanced Features

- [ ] Email integration
- [ ] Digital signature workflow
- [ ] EAD tracking
- [ ] Notification system

### Phase 4: Polish & Deploy

- [ ] UI/UX improvements
- [ ] Performance optimization
- [ ] Security hardening
- [ ] Production deployment

## 🤝 Contributing

This is a personal project, but suggestions and feedback are welcome!

## 📄 License

Private project - All rights reserved
