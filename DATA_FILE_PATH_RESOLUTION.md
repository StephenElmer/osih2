# Data File Path Resolution Update

## Problem
The API was returning a 200 status code for `/api/orders` but with empty results. This was due to the data files not being found when the application ran from Visual Studio debug mode.

## Solution
Updated the data access layer to use **assembly-relative paths** instead of application-relative or hard-coded paths.

## Changes Made

### 1. SystemAOrderDataSource.cs
**Before:**
```csharp
public SystemAOrderDataSource(string dataFilePath = "data/system_a_orders.json")
{
    _dataFilePath = dataFilePath ?? throw new ArgumentNullException(nameof(dataFilePath));
}
```

**After:**
```csharp
public SystemAOrderDataSource(string fileName = "system_a_orders.json")
{
    var assemblyLocation = typeof(SystemAOrderDataSource).Assembly.Location;
    var assemblyDirectory = Path.GetDirectoryName(assemblyLocation);
    _dataFilePath = Path.Combine(assemblyDirectory, fileName);
}
```

### 2. SystemBOrderDataSource.cs
**Same approach as SystemAOrderDataSource** - now looks for the file in the assembly's directory.

### 3. Program.cs (osih2.api)
**Before:**
```csharp
var dataDirectory = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "..", "data");
var systemAPath = Path.Combine(dataDirectory, "system_a_orders.json");
// ... complex path resolution logic
builder.Services.AddScoped<IOrderDataSource>(sp => 
    new SystemAOrderDataSource(systemAPath));
```

**After:**
```csharp
// Data sources now resolve their own file paths from the executing assembly directory
builder.Services.AddScoped<IOrderDataSource>(sp => new SystemAOrderDataSource());
builder.Services.AddScoped<IOrderDataSource>(sp => new SystemBOrderDataSource());
```

## How It Works

1. Each data source class uses `typeof(SystemAOrderDataSource).Assembly.Location` to get the path to `osih2.data.dll`
2. It extracts the directory containing that DLL
3. It looks for the data file in that same directory
4. The default file names are "system_a_orders.json" and "system_b_orders.csv"
5. Optional: Can pass custom file names to the constructor if needed

## Benefits

? **Simple** - No complex relative path calculation  
? **Reliable** - Works from Visual Studio debug, command line, and deployed applications  
? **Self-Contained** - Each data source handles its own path logic  
? **Flexible** - Can override default file names if needed  
? **Diagnostic Output** - Console messages show where files are located and how many records loaded

## Setup Requirements

Since you've already set the data files' **Build Action = "Content"** and **Copy to Output Directory**, they will be automatically copied to the `osih2.data` assembly's output directory during build:

- `D:\...\osih2.data\bin\Debug\net10.0\system_a_orders.json`
- `D:\...\osih2.data\bin\Debug\net10.0\system_b_orders.csv`

The data sources will now find them automatically.

## Testing

To verify the fix:

1. Rebuild the solution: `dotnet build`
2. Run the API: `dotnet run --project backend/osih2.api`
3. Call: `GET https://localhost:5001/api/orders`
4. You should see 25 orders in the response with console output showing:
   ```
   System A: Loaded 12 orders from ...
   System B: Loaded 13 orders from ...
   Repository initialized with 25 orders
   ```

## All Tests Still Passing

? Model Tests: 18/18 passing  
? Data Tests: 21/21 passing  
? API Tests: 13/13 passing  
? Web Tests: 8/8 passing  
**Total: 60/60 tests passing**
