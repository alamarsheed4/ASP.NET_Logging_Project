using Logging.Infrastructure;
using Logging.Application;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

//Register Azure to see Logs

builder.Logging.AddAzureWebAppDiagnostics();

// register swagger related apis 

//Register the swagger services

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//Documentation of Apis
app.UseSwagger();

//enable UI
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Logger.LogInformation("Application Started");
app.Logger.LogWarning("Please Check your name!! invalid input");
app.Logger.LogError("You have Entered Invalid Inputs please check once again!!");

app.Run();
