using osih2.data;
using osih2.model;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Register data sources
builder.Services.AddScoped<IOrderDataSource, SystemAOrderDataSource>();
builder.Services.AddScoped<IOrderDataSource, SystemBOrderDataSource>();

// Register repository
builder.Services.AddScoped(sp =>
{
    var dataSources = sp.GetRequiredService<IEnumerable<IOrderDataSource>>();
    return new OrderRepository(dataSources);
});

builder.Services.AddScoped<IOrderRepository>(sp => sp.GetRequiredService<OrderRepository>());

builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapScalarApiReference();
app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.UseExceptionHandler(exceptionHandlerApp =>
{
    exceptionHandlerApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";
        
        var exception = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;
        
        await context.Response.WriteAsJsonAsync(new
        {
            error = "An unexpected error occurred",
            details = exception?.Message
        });
    });
});

app.Run();
