# EAV System Architecture

## Project Structure
```
Demo.EAV.System/
├── Controllers/           # REST API endpoints
├── BLL/Services/         # Business logic layer
├── DAL/Repositories/     # Data access layer
├── Models/              # Domain models and DTOs
├── Interfaces/          # Contracts and abstractions
├── Extensions/          # Service registration
├── Configuration/       # IOptions configuration
└── Utils/              # Helper utilities

Demo.EAV.System.Tests/
├── MockRepositories/    # In-memory test repositories
├── Configuration/       # Configuration tests
└── [Integration Tests]  # Business logic tests
```

## Component Architecture
```
┌─────────────────────────────────────────────────────────────┐
│                    REST API Layer                           │
│  ┌───────────────────────────────────────────────────────┐  │
│  │          AdditionalDataController                     │  │
│  └───────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                 Business Logic Layer                        │
│  ┌───────────────────────────────────────────────────────┐  │
│  │              AdditionalDataService                   │  │
│  │  ┌─────────────────┐ ┌──────────────────────────────┐ │  │
│  │  │ Type Conversion │ │      Selection Fluent API   │ │  │
│  │  └─────────────────┘ └──────────────────────────────┘ │  │
│  └───────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                  Repository Layer                           │
│  ┌──────────────┐ ┌──────────────┐ ┌──────────────────────┐ │
│  │    String    │ │     Long     │ │    Decimal & Date    │ │
│  │  Repository  │ │  Repository  │ │    Repositories      │ │
│  └──────────────┘ └──────────────┘ └──────────────────────┘ │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                   Database Layer                            │
│  ┌──────────────┐ ┌──────────────┐ ┌──────────────────────┐ │
│  │   strings    │ │    longs     │ │  decimals & dates    │ │
│  │    table     │ │    table     │ │      tables          │ │
│  └──────────────┘ └──────────────┘ └──────────────────────┘ │
└─────────────────────────────────────────────────────────────┘
```

## Data Flow
```
1. Domain Object (POCO)
   ↓ [Reflection & Property Extraction]
   
2. Property Analysis
   ↓ [Type Detection & Conversion]
   
3. EAV Records (Typed)
   ↓ [Repository Pattern]
   
4. Database Storage (Type-Specific Tables)
   ↓ [Query & Merge Logic]
   
5. Reconstructed Object
```

## Key Components

### Configuration Layer
- **EavSystemOptions**: Centralized configuration with IOptions pattern
- **Connection String Management**: From appsettings.json
- **Service Registration**: Clean DI container setup

### Business Logic
- **AdditionalDataService**: Main orchestrator
- **Type Conversion**: Automatic .NET type → EAV type mapping
- **Versioning Logic**: Field-level priority management
- **Merge Strategy**: Combining base + versioned data

### Data Access
- **Type-Specific Repositories**: String, Long, Decimal, Date
- **IOptions Integration**: Configuration injection
- **Async/Await**: Proper async patterns throughout
- **Testable Design**: Interface-based with mock implementations

### Testing Strategy
- **Unit Tests**: Business logic validation
- **Integration Tests**: End-to-end scenarios
- **Mock Repositories**: In-memory implementations
- **Configuration Tests**: IOptions validation