# EAV System Demo

Enterprise-grade Entity-Attribute-Value system demonstrating dynamic schema evolution, field-level versioning, and complex data management without database migrations.

## 🎯 **Why EAV? Real-World Problems Solved**

### **Problem: Adding New Fields Requires Database Migrations**
```csharp
// Traditional approach - requires schema change
ALTER TABLE users ADD COLUMN preferred_language VARCHAR(50);
ALTER TABLE users ADD COLUMN notification_settings JSON;

// EAV approach - no schema changes needed
var user = await service.GetModel<User>(userId);
user.PreferredLanguage = "Spanish";
user.NotificationSettings = new { Email = true, SMS = false };
await service.SaveModel(user, userId, increasePriority: true);
```

### **Problem: Different Entities Need Different Fields**
```csharp
// E-commerce scenario - products have different attributes
var laptop = new Product 
{
    Name = "Gaming Laptop",
    RAM = "32GB",           // Only for electronics
    ScreenSize = "17 inch", // Only for monitors/laptops
    Warranty = "3 years"
};

var clothing = new Product 
{
    Name = "T-Shirt",
    Size = "Large",         // Only for clothing
    Color = "Blue",         // Only for physical goods
    Material = "Cotton"     // Only for textiles
};

// Both stored in same EAV tables, different fields per product type
```

### **Problem: Need to Track Field-Level Changes Over Time**
```csharp
// Salary history tracking without separate audit tables
await service.SaveModel(new Employee { Salary = 60000 }, empId, increasePriority: false); // v0
await service.SaveModel(new Employee { Salary = 65000 }, empId, increasePriority: true);  // v1
await service.SaveModel(new Employee { Salary = 70000 }, empId, increasePriority: true);  // v2

// Get salary history
var history = await service.GetUserVersionsAsync<Employee>(empId);
// Result: [60000, 65000, 70000] with timestamps and user who made changes
```

### **Problem: Complex Data Types in Flexible Schema**
```csharp
// Arrays and collections stored as multiple EAV records
var user = new User 
{
    Skills = new[] { "C#", "PostgreSQL", "Docker" },     // 3 EAV records
    ProjectIds = new List<long> { 101, 102, 103 },       // 3 EAV records  
    Permissions = new[] { "read", "write", "admin" }     // 3 EAV records
};

// Automatic handling of collections - no JSON serialization needed
await service.SaveModel(user, userId, increasePriority: true);
```

## 🔧 **Core Architecture Insights**

### **Type Separation Strategy**
The system uses separate tables for different data types for several key reasons:

```sql
-- Optimized storage and queries per type
CREATE TABLE additional_data_string (
    field_value VARCHAR(500),  -- Optimized for text data
    -- indexes on string values
);

CREATE TABLE additional_data_long (
    field_value BIGINT,        -- Optimized for numeric data  
    -- indexes on numeric ranges
);

CREATE TABLE additional_data_decimal (
    field_value DECIMAL(18,6), -- Precision for financial data
    -- indexes on decimal ranges  
);

CREATE TABLE additional_data_date (
    field_value TIMESTAMPTZ,   -- Timezone-aware dates
    -- indexes on date ranges
);
```

**Benefits:**
- **Query Performance**: Type-specific indexes and optimizations
- **Storage Efficiency**: No wasted space for type metadata
- **Data Integrity**: Database-level type validation
- **Range Queries**: Efficient numeric/date range searches

### **Versioning Logic**
```csharp
// Field-level versioning allows granular updates
var baseUser = new User { Name = "John", Age = 25, Salary = 60000 };
await service.SaveModel(baseUser, 1, increasePriority: false);  // All fields = v0

var update1 = new User { Age = 26 };  // Only age changes
await service.SaveModel(update1, 1, increasePriority: true);    // Age = v1, others stay v0

var update2 = new User { Salary = 65000 };  // Only salary changes  
await service.SaveModel(update2, 1, increasePriority: true);    // Salary = v2, Age = v1, Name = v0

// Merged result: { Name: v0, Age: v1, Salary: v2 }
```

### **Data Flow Architecture**
```
Domain Object (POCO)
    ↓ [Reflection + Type Conversion]
EAV Records (Typed)
    ↓ [Repository Pattern]
Database Tables (Type-Specific)
    ↓ [Query + Merge Strategy]
Reconstructed Object
```

## 🚀 **Practical Use Cases**

### **1. Multi-Tenant SaaS Applications**
```csharp
// Different customers need different fields
// Tenant A: Real estate CRM
var property = new Entity 
{
    Price = 250000m,
    SquareFootage = 1200,
    Bedrooms = 3,
    Bathrooms = 2
};

// Tenant B: Car dealership CRM  
var vehicle = new Entity 
{
    Price = 25000m,
    Mileage = 45000,
    Year = 2020,
    Make = "Toyota"
};

// Same EAV tables, different business contexts
```

### **2. Product Catalog Management**
```csharp
// E-commerce with diverse product types
public async Task DemoProductCatalog()
{
    // Electronics
    await service.SaveModel(new Product 
    {
        Name = "iPhone 14",
        Brand = "Apple",
        StorageGB = 128,
        ScreenSizeInches = 6.1m,
        Color = "Space Gray",
        WirelessCharging = true
    }, productId: 1);

    // Books  
    await service.SaveModel(new Product 
    {
        Name = "Clean Code",
        Author = "Robert Martin", 
        ISBN = "978-0132350884",
        Pages = 464,
        Publisher = "Prentice Hall",
        PublicationYear = 2008
    }, productId: 2);

    // Clothing
    await service.SaveModel(new Product 
    {
        Name = "Cotton T-Shirt",
        Brand = "Nike",
        Size = "Large",
        Color = "Navy Blue", 
        Material = "100% Cotton",
        WashingInstructions = "Cold wash, tumble dry low"
    }, productId: 3);
}
```

### **3. User Configuration with History**
```csharp
// Feature flags and user preferences with complete audit trail
public async Task DemoUserSettings()
{
    var userId = 100L;
    
    // Initial setup
    await service.SaveModel(new UserSettings 
    {
        Theme = "Dark",
        Language = "English", 
        EmailNotifications = true,
        BetaFeatures = false
    }, userId, increasePriority: false);

    // User changes theme
    await service.SaveModel(new UserSettings { Theme = "Light" }, 
        userId, increasePriority: true);

    // Admin enables beta features for user
    await service.SaveModel(new UserSettings { BetaFeatures = true }, 
        userId, increasePriority: true);
        
    // Final state: Theme=Light, Language=English, EmailNotifications=true, BetaFeatures=true
    // History preserved: who changed what and when
}
```

### **4. A/B Testing and Gradual Rollouts**
```csharp
// Feature rollout without code deployments
public async Task DemoFeatureRollout()
{
    var userIds = new[] { 1L, 2L, 3L, 4L, 5L };
    
    // Phase 1: Enable for 20% of users
    foreach (var userId in userIds.Take(1))
    {
        await service.SaveModel(new FeatureFlags { NewCheckoutFlow = true }, 
            userId, increasePriority: true);
    }
    
    // Phase 2: Enable for 60% of users  
    foreach (var userId in userIds.Take(3))
    {
        await service.SaveModel(new FeatureFlags { NewCheckoutFlow = true }, 
            userId, increasePriority: true);
    }
    
    // Phase 3: Rollback if issues detected
    foreach (var userId in userIds)
    {
        await service.SaveModel(new FeatureFlags { NewCheckoutFlow = false }, 
            userId, increasePriority: true);
    }
}
```

## 🔍 **Advanced Scenarios**

### **Complex Data Structures**
```csharp
// Nested objects and arrays handled automatically
var userProfile = new UserProfile 
{
    Skills = new[] { "C#", "PostgreSQL", "Redis", "Docker" },
    Certifications = new[] 
    {
        "Microsoft Certified: Azure Developer",
        "AWS Certified Solutions Architect"  
    },
    ProjectHistory = new[] { 2019, 2020, 2021, 2022 },
    ContactPreferences = new[] { "Email", "Slack" }
};

// All arrays stored as separate EAV records with proper ordering
await service.SaveModel(userProfile, userId, increasePriority: true);
```

### **Performance Optimization with Selective Loading**
```csharp
// Load only specific fields for performance
var results = await service.WithSelection<Employee>()
    .SelectMerged(
        employeeIds, 
        emp => new { 
            emp.FirstName, 
            emp.LastName, 
            emp.Salary,     // Only these 3 fields loaded
            emp.Department 
        }
    );

// Instead of loading all 50+ possible fields per employee
```

### **Migration Strategy**
```csharp
// Gradual migration from traditional tables to EAV
public async Task MigrateUsersToEAV()
{
    var traditionalUsers = await dbContext.Users.ToListAsync();
    
    foreach (var user in traditionalUsers)
    {
        // Keep core fields in original table
        // Move extended fields to EAV
        var extendedData = new UserExtended 
        {
            PreferredLanguage = user.PreferredLanguage,
            NotificationSettings = user.NotificationSettings,
            CustomFields = user.CustomFields
        };
        
        await service.SaveModel(extendedData, user.Id, increasePriority: false);
    }
}
```

## 🎓 **Key Technical Decisions**

### **Why Separate Type Tables?**
- **Performance**: Type-specific indexes and query optimization
- **Storage**: No overhead for type metadata
- **Validation**: Database-level type constraints
- **Maintenance**: Easier to optimize and maintain per type

### **Why Field-Level Versioning?**
- **Granular Updates**: Change only what's needed
- **Conflict Resolution**: Independent field evolution
- **Audit Precision**: Track changes per field
- **Performance**: Merge only changed fields

### **Why Repository Pattern?**
- **Testability**: Easy mocking for unit tests
- **Abstraction**: Hide storage complexity
- **Flexibility**: Swap implementations (SQL, NoSQL, Cache)
- **Separation**: Clear boundary between business and data logic

## 🚀 **Getting Started**

```bash
# Clone and run
git clone <repository>
cd demo-eav-system
dotnet run --project Demo.EAV.System

# API will be available at http://localhost:5000
# Swagger UI at http://localhost:5000/swagger
```

## 📊 **When to Use EAV**

### **✅ Good Fit:**
- Products with varying attributes (e-commerce)
- User profiles with custom fields
- Multi-tenant applications
- Configuration management
- Feature flags and A/B testing
- Rapid prototyping with evolving schema

### **❌ Poor Fit:**
- High-frequency transactional data
- Complex relational queries
- Heavy reporting workloads
- Static, well-defined schemas
- Performance-critical applications

---

This implementation demonstrates enterprise-grade EAV with practical business solutions - flexible data modeling without the complexity overhead of traditional approaches.