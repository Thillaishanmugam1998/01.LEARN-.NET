using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
builder.Host.UseSerilog((context, configuration) =>
{
    const string logTemplate = "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}";

    configuration
        .ReadFrom.Configuration(context.Configuration)
        .WriteTo.Console(outputTemplate: logTemplate)
        .WriteTo.File(
            path: "logs/app-.log",
            rollingInterval: RollingInterval.Day,
            outputTemplate: logTemplate);
});



// 2) Registers the services needed for MVC/API controllers (like AdminController),
builder.Services.AddControllers();


// 3) Registers API Explorer metadata services so OpenAPI/Swagger can inspect endpoints (routes, HTTP methods, parameters, and return types), especially for Minimal APIs.
builder.Services.AddEndpointsApiExplorer();

// 4) Registers the Swagger generator, which is used to generate Swagger/OpenAPI documents for the API endpoints.
builder.Services.AddSwaggerGen();

// 5) Registers 3-tier BAL and DAL services.
builder.Services.AddScoped<DAL.IDatabaseRepository, DAL.DatabaseRepository>();
builder.Services.AddScoped<BAL.IBusinessLogic, BAL.BusinessLogic>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
