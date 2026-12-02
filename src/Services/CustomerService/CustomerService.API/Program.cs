using Banking.Shared.Errors;
using CustomerService.API.Services;
using CustomerService.API.Storage;
using CustomerServiceImplementation = CustomerService.API.Services.CustomerService;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSingleton<InMemoryCustomerStore>();
builder.Services.AddHttpClient("AccountService", client =>
    client.BaseAddress = new Uri(builder.Configuration["Services:AccountServiceUrl"]!));
builder.Services.AddScoped<ICustomerService, CustomerServiceImplementation>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();
