# FocusNest - Study Companion App

A neurodivergent-focused study application designed to help users with ADHD and other neurodivergent conditions stay focused and organized while studying.

## Features

- **User Authentication**: Secure signup and login system with JWT tokens
- **Notepad**: Brain dump your thoughts and ideas
- **Task Manager**: Organize tasks with focus levels and subtasks
- **Focus Timer**: Track study sessions with a customizable stopwatch
- **Pomodoro Timer**: Use the Pomodoro technique for productivity
- **Music Player**: Listen to focus music while studying
- **Responsive Design**: Modern, clean UI that works on all devices

## Technology Stack

### Backend

- **.NET 8.0** with C#
- **Entity Framework Core** with SQLite database
- **JWT Authentication** for secure user sessions
- **ASP.NET Core Web API** for RESTful endpoints

### Frontend

- **Blazor WebAssembly** for interactive web UI
- **Blazored.LocalStorage** for client-side storage
- **Bootstrap** for responsive styling
- **Custom CSS** for modern design

## Prerequisites

- .NET 8.0 SDK
- Visual Studio 2022 or VS Code with C# extension
- Git

## Setup Instructions

### 1. Clone the Repository

```bash
git clone <repository-url>
cd StudyCompanionApp/ismobro.github.io
```

### 2. Backend Setup

```bash
cd backend

# Restore packages
dotnet restore

# Create and update database
dotnet ef database update

# Run the backend
dotnet run
```

The backend will run on `https://localhost:7001`

### 3. Frontend Setup

```bash
cd ../frontend

# Restore packages
dotnet restore

# Run the frontend
dotnet run
```

The frontend will run on `https://localhost:5001`

## Database Schema

The application uses SQLite with the following main entities:

### User

- `Id` (Primary Key)
- `Username` (Unique)
- `Email` (Unique)
- `PasswordHash` (SHA256 encrypted)
- `CreatedAt` (Timestamp)

## API Endpoints

### Authentication

- `POST /api/auth/signup` - User registration
- `POST /api/auth/login` - User login

### Request/Response Format

#### Signup Request

```json
{
  "username": "string",
  "email": "string",
  "password": "string"
}
```

#### Login Request

```json
{
  "username": "string",
  "password": "string"
}
```

#### Authentication Response

```json
{
  "message": "string",
  "token": "JWT_TOKEN",
  "user": {
    "id": 1,
    "username": "string",
    "email": "string"
  }
}
```

## Usage

1. **First Time Users**: Navigate to `/signup` to create an account
2. **Returning Users**: Use `/login` or `/signup` (both pages have tabs for switching)
3. **After Authentication**: Access all features through the sidebar navigation
4. **Logout**: Use the logout button in the top-right corner

## Features in Detail

### Authentication System

- Secure JWT-based authentication
- Automatic token storage in local storage
- Protected routes for authenticated users
- Automatic logout on token expiration

### Study Tools

- **Notepad**: Simple text editor for quick notes
- **Task Manager**: Create, edit, and track tasks with focus levels
- **Focus Timer**: Customizable stopwatch for study sessions
- **Pomodoro**: 25-minute focus sessions with 5-minute breaks
- **Music Player**: Built-in audio player for focus music

## Development

### Project Structure

```
ismobro.github.io/
├── backend/                 # .NET Web API
│   ├── Controllers/        # API endpoints
│   ├── Migrations/         # Database migrations
│   └── AppDbContext.cs     # Database context
├── frontend/               # Blazor WebAssembly
│   ├── Components/         # UI components
│   │   ├── Pages/         # Page components
│   │   └── Services/      # Business logic services
│   └── Layout/            # Layout components
```

### Adding New Features

1. Create new components in `frontend/Components/Pages/`
2. Add navigation in `frontend/Layout/NavMenu.razor`
3. Update authentication guards as needed
4. Add backend endpoints if required

## Security Features

- Password hashing using SHA256
- JWT token authentication
- Protected API endpoints
- Input validation and sanitization
- CORS configuration for development

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## License

This project is licensed under the MIT License.

## Support

For issues and questions, please create an issue in the repository.

---

**Remember**: "Progress, not perfection." - Focus on making steady progress rather than achieving perfection.
