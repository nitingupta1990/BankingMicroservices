using AccountService.API.Services;
using AccountService.API.Storage;
using AccountServiceImplementation = AccountService.API.Services.AccountService;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSingleton<InMemoryAccountStore>();
builder.Services.AddHttpClient<CustomerClient>(client =>
    client.BaseAddress = new Uri(builder.Configuration["Services:CustomerServiceUrl"]!));
builder.Services.AddScoped<IAccountService, AccountServiceImplementation>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
