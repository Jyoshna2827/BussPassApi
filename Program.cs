
using BussPassApi.Interfaces;
using BussPassApi.Services;
using BussPassApi.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Dependency Injection (Repositories + Services)
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IRouteRepository, RouteRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<ITempPassRepository, TempPassRepository>();

builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IRouteService, RouteService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<ITempPassService, TempPassService>();
builder.Services.AddScoped<IBulkRegistrationRepository, BulkRegistrationRepository>();
builder.Services.AddScoped<IBulkRegistrationService, BulkRegistrationService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Bus Pass API V1");
    c.RoutePrefix = string.Empty; // So Swagger opens at http://localhost:5000/
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
