# Order Status Integration Hub (osih2) - Implementation Plan

## Project Overview

Build a backend service integrating order data from two mock source systems (System A: JSON, System B: CSV) with unified API and interactive web interface. 3-hour time constraint with emphasis on documentation, problem-solving approach, and code quality.

## User Requirements Summary

? **Search Endpoint**: Implement BOTH status filtering AND date range filtering  
? **Frontend Layout**: Split-pane design (right: filters/table, left: order details)  
? **Table Interaction**: "View" link on each order populates order details area  
? **Default State**: "No Order Selected" message when no order displayed  
? **Styling**: Bootstrap 5 defaults (no custom CSS needed)  
? **Testing**: Unit tests focus (no integration tests required)  
? **Search Behavior**: Submit button (not real-time filtering)  

## Evaluation Priorities

1. **Documentation Clarity** (Highest) - Clear approach and easy to run
2. **Problem-Solving Approach** - Data normalization and integration solution
3. **Code Quality & Organization** - Readable, maintainable, well-structured
4. **Prioritization** - Effective time management within 3-hour limit
5. **Error Handling** - Edge case and failure handling
6. **Feature Completeness** - Percentage of requirements implemented

## Technology Stack

- **.NET 10** with **C# 14**
- **ASP.NET Core Web API** with **OpenAPI/Scalar**
- **ASP.NET Core Razor Pages** with **Bootstrap 5**
- **jQuery Unobtrusive Validation**
- **IHttpClientFactory** for HTTP communication
- **xUnit** for unit testing
- **Moq** for mocking
- **In-memory data storage** (no database)

## Project Structure

```
osih2/
??? README.md                    # Main project documentation
??? PLAN.md                      # This file - implementation roadmap
??? requirements.md              # Technical assessment requirements
??? osih2.sln                    # Solution file
??? model/
?   ??? osih2.model/            # Shared models and interfaces
?   ?   ??? Order.cs
?   ?   ??? OrderStatus.cs
?   ?   ??? IOrderRepository.cs
?   ?   ??? [other models]
?   ??? osih2.model.tests/       # Model unit tests
?       ??? [test files]
??? data/
?   ??? osih2.data/             # Data access layer
?   ?   ??? IOrderDataSource.cs
?   ?   ??? SystemAOrderDataSource.cs
?   ?   ??? SystemBOrderDataSource.cs
?   ?   ??? OrderRepository.cs
?   ?   ??? [parsers/helpers]
?   ??? osih2.data.tests/        # Data access unit tests
?   ?   ??? [test files]
?   ??? system_a_orders.json    # System A sample data (DO NOT MODIFY)
?   ??? system_b_orders.csv     # System B sample data (DO NOT MODIFY)
??? backend/
?   ??? osih2.api/              # ASP.NET Core Web API
?   ?   ??? Controllers/
?   ?   ?   ??? HealthController.cs
?   ?   ?   ??? OrdersController.cs
?   ?   ??? Program.cs          # OpenAPI/Scalar configuration
?   ?   ??? [other files]
?   ??? osih2.api.tests/         # API unit tests
?       ??? [test files]
??? frontend/
    ??? osih2.web/              # ASP.NET Core Razor Pages Web App
    ?   ??? Pages/
    ?   ?   ??? Index.cshtml    # Main page with split layout
    ?   ?   ??? Index.cshtml.cs
    ?   ?   ??? Shared/
    ?   ?   ?   ??? _Layout.cshtml
    ?   ?   ??? [other pages]
    ?   ??? Services/
    ?   ?   ??? IOrderService.cs
    ?   ?   ??? OrderService.cs
    ?   ??? wwwroot/
    ?   ?   ??? css/
    ?   ?   ??? js/
    ?   ??? Program.cs
    ?   ??? [other files]
    ??? osih2.web.tests/         # Web app unit tests
        ??? [test files]
```

## Implementation Phases

### Phase 1: Domain Models & Interfaces (osih2.model)

**Objectives:**
- Define shared data structures used across all layers
- Create abstractions for extensibility
- Ensure type safety with enums

**Tasks:**

1. **Order Record** (`Order.cs`)
   - Properties: OrderId, SourceSystem, CustomerName, OrderDate (ISO format), TotalAmount, Status
   - Immutable record type for consistency

2. **OrderStatus Enum** (`OrderStatus.cs`)
   - Values: Pending, Processing, Shipped, Completed, Cancelled
   - Include static conversion methods (FromSystemACode, FromSystemBCode)

3. **IOrderRepository Interface** (`IOrderRepository.cs`)
   - GetAllOrdersAsync() ? Task<IEnumerable<Order>>
   - GetOrderByIdAsync(string orderId) ? Task<Order?>
   - GetOrdersByStatusAsync(string status) ? Task<IEnumerable<Order>>
   - GetOrdersByDateRangeAsync(string startDate, string endDate) ? Task<IEnumerable<Order>>
   - GetOrdersByStatusAndDateRangeAsync(string? status, string? startDate, string? endDate) ? Task<IEnumerable<Order>>

4. **IOrderDataSource Interface** (`IOrderDataSource.cs`)
   - GetOrdersAsync() ? Task<IEnumerable<Order>>

**Test Strategy (TDD):**
- ? OrderStatus enum converts correctly from System A codes
- ? OrderStatus enum converts correctly from System B codes
- ? Order record creation with valid data
- ? IOrderRepository interface contract tests

**Test Files**: `osih2.model.tests/OrderStatusTests.cs`, `osih2.model.tests/OrderTests.cs`

---

### Phase 2: Data Access Layer (osih2.data)

**Objectives:**
- Parse both data file formats correctly
- Normalize dates and status codes
- Provide unified order repository
- Enable future system additions

**Tasks:**

1. **System A Parser** (`SystemAOrderDataSource.cs`)
   - Load `system_a_orders.json` from data folder
   - Deserialize JSON to Order records
   - Status conversion: "PEND" ? "Pending", "PROC" ? "Processing", etc.
   - Preserve ISO date format (already YYYY-MM-DD)
   - Implement IOrderDataSource

2. **System B Parser** (`SystemBOrderDataSource.cs`)
   - Load `system_b_orders.csv` from data folder
   - Parse CSV using manual parsing or library
   - Map CSV columns to Order records
   - Convert numeric status (1-5) to normalized names
   - Convert date format MM/DD/YYYY ? YYYY-MM-DD
   - Implement IOrderDataSource

3. **Order Repository** (`OrderRepository.cs`)
   - Constructor accepts IOrderDataSource implementations
   - Load data from all sources on initialization
   - Store combined results in memory
   - Implement IOrderRepository interface
   - Methods: GetAllOrdersAsync, GetOrderByIdAsync, GetOrdersByStatusAsync, GetOrdersByDateRangeAsync, GetOrdersByStatusAndDateRangeAsync

4. **Helper Classes**
   - `DateHelper.cs` - Date conversion utilities
   - `StatusConverter.cs` - Status code conversion logic

**Test Strategy (TDD):**
- ? SystemA parser correctly loads and maps JSON
- ? SystemA parser converts status codes correctly
- ? SystemB parser correctly parses and maps CSV
- ? SystemB parser converts numeric status to names
- ? SystemB parser converts US date format to ISO
- ? Repository loads data from both sources (25 total)
- ? Repository filters by status correctly
- ? Repository filters by date range (inclusive)
- ? Repository combines status + date filters
- ? Repository returns empty results for no matches

**Test Files**: `osih2.data.tests/SystemAOrderDataSourceTests.cs`, `osih2.data.tests/SystemBOrderDataSourceTests.cs`, `osih2.data.tests/OrderRepositoryTests.cs`

---

### Phase 3: API Layer (osih2.api)

**Objectives:**
- Expose REST endpoints for order queries
- Provide interactive API documentation
- Handle errors gracefully with proper HTTP status codes

**Tasks:**

1. **Project Setup** (`Program.cs`)
   - Add OpenAPI/Swagger NuGet packages
   - Configure DI: Register IOrderRepository and IOrderDataSource implementations
   - Configure OpenAPI: Set title, description, version
   - Replace Swagger UI with Scalar: `app.MapScalarApiReference()`
   - Configure CORS if needed for local frontend

2. **Health Controller** (`Controllers/HealthController.cs`)
   - Endpoint: `GET /api/health`
   - Response: `{ "status": "healthy" }`
   - Status Code: 200 OK

3. **Orders Controller** (`Controllers/OrdersController.cs`)
   - **GET /api/orders** - Get all orders, return array, status 200
   - **GET /api/orders/{orderId}** - Get specific order, return single order or 404
   - **GET /api/orders/search** - Combined search endpoint
     - Query params: status (optional), startDate (optional), endDate (optional)
     - Examples: ?status=Processing, ?startDate=2024-11-15&endDate=2024-11-20, ?status=Completed&startDate=2024-11-10&endDate=2024-11-30
     - Response: Array of filtered Order objects, status 200 or 400 for invalid params

4. **Error Handling Middleware**
   - Global exception handler
   - Return 500 with error message
   - Log errors (Console.WriteLine acceptable)

5. **OpenAPI Configuration**
   - Add XML comments to all controllers and action methods
   - Scalar UI accessible at `/scalar/v1`

**Test Strategy (TDD):**
- ? Health endpoint returns 200 with { "status": "healthy" }
- ? GET /api/orders returns 200 with all orders
- ? GET /api/orders/{orderId} returns 200 for valid ID
- ? GET /api/orders/{orderId} returns 404 for invalid ID
- ? GET /api/orders/search?status=Processing filters correctly
- ? GET /api/orders/search?startDate=X&endDate=Y filters correctly
- ? GET /api/orders/search with both status and date range filters correctly
- ? Invalid date format returns 400
- ? Serialization returns proper JSON structure

**Test Files**: `osih2.api.tests/OrdersControllerTests.cs`, `osih2.api.tests/HealthControllerTests.cs`

---

### Phase 4: Web Application Layer (osih2.web)

**Objectives:**
- Display orders with split-pane layout
- Provide search/filter interface
- Allow order selection and detail viewing

**Tasks:**

1. **Project Setup** (`Program.cs`)
   - Add Bootstrap 5 to layout
   - Register IHttpClientFactory
   - Register IOrderService
   - Configure API base URL

2. **Order Service** (`Services/OrderService.cs`)
   - Interface: `IOrderService`
   - Methods: GetAllOrdersAsync(), GetOrderByIdAsync(orderId), SearchOrdersAsync(status?, startDate?, endDate?)
   - Use IHttpClientFactory to call API endpoints
   - Handle errors gracefully (return empty list or null)

3. **Index Page** (`Pages/Index.cshtml` and `Index.cshtml.cs`)
   - **Page Model (IndexModel)**
     - Properties: AllOrders, SelectedOrder, FilterStatus, FilterStartDate, FilterEndDate, SearchResults
     - Methods: OnGet() - Load all orders on page load, OnPostSearch() - Handle search form submission, OnGetSelectOrder(orderId) - Get order details

   - **HTML Layout (Split Pane)**
     - Left side (40%): Order details or "No Order Selected"
     - Right side (60%): Search form (status dropdown, date range inputs) + orders table
     - Table columns: Order ID, Customer, Date, Amount, Status, System (with badge), View link
     - View link calls JavaScript to fetch and display order details

4. **JavaScript for Order Selection** (`wwwroot/js/orders.js`)
   - selectOrder(orderId) - Fetch order from API and display
   - displayOrderDetails(order) - Populate order details pane
   - displayError(message) - Show error messages

5. **Layout** (`Pages/Shared/_Layout.cshtml`)
   - Add Bootstrap 5 CDN
   - Add navbar with project name
   - Add link to API documentation (/scalar/v1)
   - Responsive design

**Test Strategy (TDD):**
- ? IndexModel.OnGet() loads all orders
- ? IndexModel.OnPostSearch() filters by status
- ? IndexModel.OnPostSearch() filters by date range
- ? IndexModel.OnPostSearch() combines filters
- ? OrderService.GetAllOrdersAsync() calls API correctly
- ? OrderService.SearchOrdersAsync() calls API with correct parameters
- ? OrderService handles API errors gracefully

**Test Files**: `osih2.web.tests/IndexModelTests.cs`, `osih2.web.tests/OrderServiceTests.cs`

---

## Implementation Timeline (3-Hour Constraint)

### Hour 1: Foundation & Data Layer (0:00-1:00)
- **0:00-0:10** - Create all projects, add NuGet dependencies, set up DI
- **0:10-0:25** - Phase 1: Implement osih2.model (Order, OrderStatus, interfaces) + basic tests
- **0:25-0:45** - Phase 2: Implement osih2.data (parsers, repository) + tests
- **0:45-1:00** - Run ALL tests for Phase 1 & 2, verify data loads correctly

**Checkpoint:** ? All model and data tests passing, 25 orders loaded successfully

### Hour 2: API Layer (1:00-2:00)
- **1:00-1:15** - Phase 3a: Set up osih2.api project, configure OpenAPI/Scalar and DI
- **1:15-1:35** - Phase 3b: Implement Health + Orders controllers (all endpoints)
- **1:35-1:50** - Phase 3c: Add error handling, XML comments, Scalar configuration
- **1:50-2:00** - Run ALL tests (model + data + API), verify endpoints in Scalar

**Checkpoint:** ? All API endpoints working, Scalar docs accessible at /scalar/v1

### Hour 2-3: Web Application (2:00-2:35)
- **2:00-2:10** - Phase 4a: Set up osih2.web, add Bootstrap, configure DI
- **2:10-2:25** - Phase 4b: Create Index page with split-pane layout + OrderService
- **2:25-2:35** - Phase 4c: Add JavaScript for order selection, test end-to-end

**Checkpoint:** ? Web app displays orders, can select and view details, search works

### Hour 3: Documentation & Final Polish (2:35-3:00)
- **2:35-2:50** - Write comprehensive README (setup, API docs, decisions, time management)
- **2:50-2:55** - Final test run: `dotnet test` (all projects)
- **2:55-3:00** - Verify everything builds and runs, document any known limitations

**Final Checkpoint:** ? All tests passing, README complete, app fully functional

---

## Prioritization Strategy

### Must Have ? (Core Requirements)
1. Parse both data files (JSON and CSV)
2. Normalize status codes to: Pending, Processing, Shipped, Completed, Cancelled
3. Normalize dates to ISO format (YYYY-MM-DD)
4. API endpoints: GET /api/orders, GET /api/orders/{orderId}, GET /api/health
5. Search endpoint: GET /api/orders/search (with status AND date range options)
6. Web interface: Split pane layout with table, search, and order details
7. Comprehensive README with setup instructions
8. Code organized and readable
9. Unit tests for all layers
10. All tests passing

### Nice to Have ?? (If Time Permits)
- Error handling edge cases (invalid dates, missing data)
- Form validation on frontend
- Bootstrap styling enhancements
- API response pagination
- Order count display

### Deferred (After 3 Hours)
- Database backend
- Authentication/authorization
- Advanced logging
- Deployment to cloud
- Production-grade error handling
- Performance optimization

---

## Key Design Decisions

### 1. Record Types for Models
- Use C# 14 record types for Order and other models
- Immutable, value-based equality, concise syntax

### 2. Single Search Endpoint with Optional Parameters
- `GET /api/orders/search?status=Processing&startDate=2024-11-15&endDate=2024-11-20`
- Supports: status only, date range only, or both

### 3. In-Memory Data Storage
- Load all data on application startup
- Acceptable for 25 orders
- No external dependencies

### 4. Data Source Abstraction (IOrderDataSource)
- Each system (A & B) has dedicated parser class
- Repository composition pattern
- New systems added by creating new IOrderDataSource implementation

### 5. Date Format Standardization: ISO 8601 (YYYY-MM-DD)
- Language and locale independent
- Sortable (lexicographic sorting matches chronological)
- International standard

### 6. Status Normalization with Enum
- Enum for type safety instead of strings
- User-friendly names (not code numbers)
- Single source of truth for status values

### 7. Split-Pane Frontend Layout
- Left pane (40%): Selected order details
- Right pane (60%): Search form, results table
- Table with "View" link to select order
- Clean separation of concerns

### 8. Search-on-Submit Behavior
- Search form with Submit button (not real-time)
- Simpler implementation, more predictable UX
- Reduces unnecessary API calls

### 9. OpenAPI with Scalar (Not Swagger)
- Scalar provides better UX than default Swagger UI
- Modern, clean interface

### 10. IHttpClientFactory for Web App
- Built-in resilience patterns
- Connection pooling
- Industry standard for .NET HTTP communication

---

## Test Strategy by Layer

### Model Tests (osih2.model.tests)
- OrderStatus enum conversion from System A codes (PEND, PROC, SHIP, COMP, CANC)
- OrderStatus enum conversion from System B codes (1, 2, 3, 4, 5)
- Order record creation and validation
- Repository interface contract tests

### Data Tests (osih2.data.tests)
- SystemAOrderDataSource loads JSON and maps fields correctly
- SystemBOrderDataSource parses CSV and maps fields correctly
- Status code mappings are accurate
- Date format conversions work properly
- OrderRepository combines both sources correctly
- Repository filters work: status only, date range only, combined
- Returns empty collection when no matches

### API Tests (osih2.api.tests)
- GET /api/health returns 200 with { "status": "healthy" }
- GET /api/orders returns 200 with all 25 orders
- GET /api/orders/{orderId} returns 200 for valid ID
- GET /api/orders/{orderId} returns 404 for invalid ID
- GET /api/orders/search filters correctly by status
- GET /api/orders/search filters correctly by date range
- GET /api/orders/search combines filters correctly
- Invalid parameters return 400
- JSON serialization is correct

### Web Tests (osih2.web.tests)
- OrderService calls API endpoints correctly
- OrderService handles errors gracefully
- IndexModel loads all orders on get
- IndexModel filters correctly on search
- Page model properties initialize correctly

### Test Execution Workflow
```
After Phase 1: dotnet test osih2.model.tests
After Phase 2: dotnet test osih2.model.tests osih2.data.tests
After Phase 3: dotnet test osih2.model.tests osih2.data.tests osih2.api.tests
After Phase 4: dotnet test (all)
Before Submit: dotnet build && dotnet test (all)
```

---

## Error Handling Strategy

### Data Layer
- Gracefully skip malformed records in data files
- Log parse errors (Console.WriteLine acceptable)
- Return empty collections rather than throwing

### API Layer
- **400 Bad Request**: Invalid date format, invalid status value, end date before start date
- **404 Not Found**: Order ID does not exist
- **500 Internal Server Error**: Unexpected errors (log the exception)
- Consistent error response format

### Web Layer
- Catch HTTP exceptions, display user-friendly message
- "Failed to load orders" if API unreachable
- "Failed to load order details" on detail fetch error

---

## Known Constraints & Limitations

- **3-hour time limit** - May not implement all polish/features
- **In-memory storage** - No persistence across restarts
- **No authentication** - All endpoints publicly accessible
- **No pagination** - Works for 25 orders only
- **Basic UI** - Functional but not highly polished
- **Limited edge cases** - Common scenarios handled, unusual cases may not
- **No caching** - All requests hit data/API layer
- **No API versioning** - Single version only
- **Simple error logging** - Console.WriteLine instead of proper logging framework
- **No database** - Would be first improvement for scalability

---

## Success Criteria

? **All Tests Pass** - `dotnet test` returns 0 exit code  
? **Core Features Work** - List orders, retrieve by ID, filter, display in UI  
? **Data Normalized** - Consistent dates and statuses  
? **API Documented** - Scalar interface at /scalar/v1  
? **README Complete** - Setup, API docs, decisions documented  
? **Code Quality** - Organized, readable, follows SOLID principles  
? **No Build Errors** - Solution builds successfully  

---

## Next Steps

1. ? Confirm PLAN.md aligns with vision (this document)
2. ? Create solution structure and projects
3. ? Implement Phase 1 (osih2.model) with tests
4. ? Implement Phase 2 (osih2.data) with tests
5. ? Implement Phase 3 (osih2.api) with tests
6. ? Implement Phase 4 (osih2.web) with tests
7. ? Write comprehensive README
8. ? Final verification: All tests pass, app runs end-to-end
9. ? Ready for submission

---

**Total Estimated Effort**: 3 hours with focus on Must-Have items  
**Success Definition**: Core features working, well-documented, tests passing, code organized
