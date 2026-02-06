# Trading Training Platform - Setup Guide

## Prerequisites

- Node.js 18+ (for frontend)
- .NET SDK 8.0 (for backend)
- MySQL 8.0 (or Docker)
- Docker & Docker Compose (optional, for containerized setup)

## Quick Start with Docker

The easiest way to run the entire stack:

```bash
# Clone the repository
cd MyApp

# Start all services
docker-compose up -d

# View logs
docker-compose logs -f
```

Services will be available at:
- Frontend: http://localhost:3000
- Backend API: http://localhost:5000
- Swagger UI: http://localhost:5000/swagger
- MySQL: localhost:3306

## Manual Setup

### Database Setup

1. Install MySQL 8.0
2. Run the schema script:
   ```bash
   mysql -u root -p < database/schema.sql
   ```
3. Run the seed data (optional, for development):
   ```bash
   mysql -u root -p trading_platform < database/seed-data.sql
   ```

### Backend Setup

1. Navigate to backend:
   ```bash
   cd backend
   ```

2. Update connection string in `src/TradingPlatform.API/appsettings.json`

3. Restore packages and build:
   ```bash
   dotnet restore
   dotnet build
   ```

4. Run migrations (if using EF migrations):
   ```bash
   cd src/TradingPlatform.API
   dotnet ef database update
   ```

5. Run the API:
   ```bash
   dotnet run
   ```

### Frontend Setup

1. Navigate to frontend:
   ```bash
   cd frontend
   ```

2. Install dependencies:
   ```bash
   npm install
   ```

3. Create `.env.local` file:
   ```
   NEXT_PUBLIC_API_URL=http://localhost:5000/api
   NEXT_PUBLIC_RAZORPAY_KEY=your_razorpay_key
   ```

4. Run development server:
   ```bash
   npm run dev
   ```

## Default Credentials

After running seed data:

| Role | Email | Password |
|------|-------|----------|
| Admin | admin@tradinglearn.com | Admin@123 |
| Instructor | rajesh.sharma@tradinglearn.com | Instructor@123 |
| Student | student1@example.com | Student@123 |

**Note:** These are development-only credentials. Change them in production!

## Environment Variables

### Backend (appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=trading_platform;User=root;Password=yourpassword;"
  },
  "Jwt": {
    "Secret": "your-super-secret-key-at-least-32-characters",
    "Issuer": "TradingPlatform",
    "Audience": "TradingPlatformUsers",
    "ExpirationMinutes": "15"
  },
  "Razorpay": {
    "KeyId": "your_razorpay_key_id",
    "KeySecret": "your_razorpay_key_secret"
  }
}
```

### Frontend (.env.local)

```
NEXT_PUBLIC_API_URL=http://localhost:5000/api
NEXT_PUBLIC_RAZORPAY_KEY=your_razorpay_key_id
```

## Project Structure

```
MyApp/
├── frontend/          # Next.js application
├── backend/           # .NET Core API
├── database/          # SQL scripts
├── docs/              # Documentation
└── docker-compose.yml # Docker configuration
```

## API Documentation

Once the backend is running, access Swagger UI at:
http://localhost:5000/swagger

## Troubleshooting

### Database Connection Issues
- Verify MySQL is running
- Check connection string matches your MySQL credentials
- Ensure the database exists

### CORS Errors
- Verify frontend URL is in the allowed origins list in `appsettings.json`

### JWT Token Errors
- Ensure the JWT secret is at least 32 characters
- Check token expiration settings

## Production Deployment

1. Update all environment variables with production values
2. Enable HTTPS
3. Set up proper database credentials
4. Configure Razorpay production keys
5. Set up CI/CD pipeline
6. Configure monitoring and logging
