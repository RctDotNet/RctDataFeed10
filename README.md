# RctDataFeed10

A comprehensive multi-platform data feed management solution featuring cross-platform MAUI desktop application and ASP.NET Core Blazor web application for managing product data, customer information, and user access controls.

## Overview

RctDataFeed10 is a sophisticated business application designed to manage data feeds, product catalogs, customer relationships, and user permissions. It provides both desktop (MAUI) and web (Blazor) interfaces, with secure Azure Active Directory authentication and a robust service-oriented architecture.

## Project Structure

### Core Projects

- **RctDataFeed10**: MAUI cross-platform desktop application (Windows, macOS, iOS, Android support)
- **RctDataFeed10.Web**: ASP.NET Core Blazor web application with interactive components
- **RctDataFeed10.Shared**: Shared Blazor components and services library
- **RctDataFeed10.Data**: Data access layer with brokers and foundation services

### Key Features

#### Data Management
- **Product Management**: Product lines, exclusions, and categorization
- **Customer Management**: Customer records, balances, and company information
- **User Management**: Data feed users, registered users, and user permissions
- **Hierarchical Categorization**: Categories, sub-categories, and warp categories
- **Manufacturers & Pillars**: Product manufacturer and pillar management
- **Exclusions**: Product and line exclusion rules per customer

#### Authentication & Security
- Azure Active Directory (Azure AD) integration using MSAL
- Role-based access control
- Secure token-based authentication
- Cross-platform identity management

#### User Interface
- Rich Blazor components with interactive rendering
- Custom UI components (buttons, editors, file inputs, headers)
- Responsive layout with navigation menus
- Login/logout functionality

#### Logging & Monitoring
- Data feed logging and audit trails
- HTTP request/response logging
- Structured logging capabilities

## Architecture

### Design Patterns

- **Service-Oriented Architecture**: Layered services for business logic
- **Broker Pattern**: Specialized brokers for API and logging operations
- **Dependency Injection**: Comprehensive DI throughout the application
- **Exception Handling**: Detailed exception hierarchy for validation and service errors

### Technology Stack

- **Framework**: .NET 8+
- **Desktop**: MAUI (Multi-platform App UI)
- **Web**: ASP.NET Core Blazor
- **Authentication**: Microsoft Identity (MSAL)
- **API Communication**: HttpClient with custom handlers
- **Styling**: CSS with responsive design

## Prerequisites

- **.NET 8 SDK** or later
- **Visual Studio 2022** (recommended) or Visual Studio Code
- **Git**
- **Azure AD Tenant** (for authentication)

### Optional
- **Android Studio** (for Android development)
- **Xcode** (for iOS/macOS development)

## Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/YOUR_USERNAME/RctDataFeed10.git
cd RctDataFeed10
```

### 2. Configure Azure AD

Update the Azure AD configuration in:
- `RctDataFeed10/MSALClient/MsalConfig.cs`
- `RctDataFeed10/MSALClient/AzureADConfig.cs`

Add your Azure AD tenant ID, client ID, and other credentials.

### 3. Restore Dependencies

```bash
dotnet restore
```

## Building

### Build All Projects

```bash
dotnet build RctDataFeed10.slnx
```

### Build Specific Project

```bash
# Web project
dotnet build RctDataFeed10.Web

# MAUI project
dotnet build RctDataFeed10

# Data project
dotnet build RctDataFeed10.Data

# Shared project
dotnet build RctDataFeed10.Shared
```

## Running

### Run Web Application

```bash
cd RctDataFeed10.Web
dotnet run
```

The web application will be available at `https://localhost:7000` (or as configured in `launchSettings.json`)

### Run Desktop Application (MAUI)

```bash
cd RctDataFeed10
dotnet run
```

For specific platforms:

```bash
# Windows
dotnet run -f net8.0-windows

# macOS
dotnet run -f net8.0-maccatalyst

# iOS
dotnet run -f net8.0-ios

# Android
dotnet run -f net8.0-android
```

## Configuration

### Application Settings

Configuration files are located in:
- `RctDataFeed10.Web/appsettings.json` - Web application settings
- `RctDataFeed10.Web/appsettings.Development.json` - Development settings
- `RctDataFeed10.Data/appsettings.json` - Data layer settings

### Environment Variables

- `AZURE_TENANT_ID` - Azure AD tenant ID
- `AZURE_CLIENT_ID` - Azure AD client ID
- `API_BASE_URL` - Base URL for API calls

## Development

### Code Organization

```
RctDataFeed10.Data/
├── Brokers/
│   ├── Apis/              # API communication
│   ├── DateTimes/         # Time-related utilities
│   └── Loggings/          # Logging infrastructure
├── Models/
│   ├── Foundations/       # Core data models
│   ├── Settings/          # Configuration models
│   └── Views/             # View models
└── Services/
    ├── Foundations/       # Foundation services for entities
    └── Views/             # View-specific services

RctDataFeed10.Shared/
├── Components/            # Reusable Blazor components
├── Layout/                # Layout components
├── Pages/                 # Blazor page components
└── Services/              # Shared application services

RctDataFeed10.Web/
├── Components/            # Web-specific components
├── Services/              # Web application services
└── wwwroot/               # Static files

RctDataFeed10/
├── MSALClient/            # Azure AD authentication
├── Services/              # MAUI-specific services
├── Views/                 # XAML views
└── Platforms/             # Platform-specific code
```

### Building New Features

1. Create models in `RctDataFeed10.Data/Models/Foundations/`
2. Create brokers for data access in `RctDataFeed10.Data/Brokers/`
3. Implement services in `RctDataFeed10.Data/Services/`
4. Create UI components in `RctDataFeed10.Shared/Components/` or `Pages/`
5. Wire up DI in the appropriate `Program.cs`

## Services

### Available Data Services

The application provides comprehensive CRUD services for:
- Categories & SubCategories
- Company Categories & Types
- Customers & Customer Balances
- Manufacturers & Pillars
- Product Lines & Exclusions
- Users (DataFeed Users, Registered Users)
- Statuses & Configurations
- Warp Categories & Classifications

### HTTP Logging

The application includes `HttpLoggingHandler` for detailed HTTP request/response logging in development scenarios.

## Authentication Flow

1. User initiates login in MAUI or Web app
2. MSAL handles Azure AD authentication
3. Access token acquired and cached
4. Token used in `TokenAuthorizationHandler` for API calls
5. Refresh token used for session persistence

## Error Handling

The application implements comprehensive exception handling:
- `ValidationException` - Input validation errors
- `DependencyException` - External service failures
- `ServiceException` - Business logic errors
- `OperationException` - Operation-specific failures

## Contributing

1. Create a feature branch: `git checkout -b feature/YourFeatureName`
2. Make your changes
3. Commit with clear messages: `git commit -m "Add YourFeatureName"`
4. Push to branch: `git push origin feature/YourFeatureName`
5. Open a Pull Request

## Support

For issues, questions, or suggestions, please open an issue on the GitHub repository.

## License

[Add your license information here]

## Changelog

### Version 1.0.0
- Initial release
- Multi-platform MAUI support
- Blazor web application
- Azure AD integration
- Comprehensive data management features

---

**Last Updated**: January 19, 2026
