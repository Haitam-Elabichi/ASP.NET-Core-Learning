// =====================================================================
//  Program.cs = the START of the application.
//  It has 3 parts, ALWAYS in this order:
//    1) builder.Services.Add...   -> register the services (tools) we need
//    2) builder.Build()           -> create the app (services are now LOCKED)
//    3) app.Use... / app.Map...   -> set up how requests are handled, then Run
// =====================================================================

using HRsystem.Data;                    // gives us ApplicationDbContext
using Microsoft.EntityFrameworkCore;    // gives us UseSqlServer(...)

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------
// PART 1: SERVICES (everything here must be BEFORE builder.Build())
// ---------------------------------------------------------------------

// Enables Controllers (like ProductsController).
builder.Services.AddControllers();

// OpenAPI = a description of your API (all endpoints) in JSON.
builder.Services.AddOpenApi();

// Swagger = a web page to TEST your API in the browser (no Postman needed).
builder.Services.AddSwaggerGen();

// Register the database.
// "Dependency Injection": ASP.NET will create ApplicationDbContext for us and
// give it to any controller that asks for it in its constructor.
builder.Services.AddDbContext<ApplicationDbContext>(builder =>
{
    // CONNECTION STRING = the address of the database:
    //   server=.                    -> SQL Server on THIS computer
    //   database=Products           -> the name of the database
    //   integrated security=true    -> log in with your Windows account
    //                                  (other option: "user id=haitam; password=root")
    //   TrustServerCertificate=True -> accept the local SSL certificate
    builder.UseSqlServer("server=.; database=Products; integrated security=true; TrustServerCertificate=True");
});

// ---------------------------------------------------------------------
// PART 2: BUILD THE APP (after this line you CANNOT add services anymore)
// ---------------------------------------------------------------------
var app = builder.Build();

// ---------------------------------------------------------------------
// PART 3: PIPELINE = what happens to each HTTP request, step by step
// ---------------------------------------------------------------------

// Only in Development (on your computer), not in Production.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();      // creates the API description (JSON)
    app.UseSwaggerUI();    // creates the test page -> https://localhost:7149/swagger
}

// If someone uses http://, send them to https:// (secure).
app.UseHttpsRedirection();

// Checks permissions ([Authorize]). We don't use it yet, but it's ready.
app.UseAuthorization();

// Connects the URLs (api/Products, ...) to the controller methods.
app.MapControllers();

// Start the app and wait for requests.
app.Run();
