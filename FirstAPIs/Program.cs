using FirstAPIs.Controllers;
//using FirstAPIs.Controllers.ASP.NetCore_intro.Controllers;

var builder = WebApplication.CreateBuilder(args);

// ------------------------------------
// Add services to the container
// ------------------------------------

builder.Services.AddControllers();

// Dependency Injection
builder.Services.AddScoped<IPatientRepository, InMemoryPatientRepository>();
// builder.Services.AddSingleton<IPatientRepository, InMemoryPatientRepository>();
// builder.Services.AddTransient<IPatientRepository, InMemoryPatientRepository>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ------------------------------------
// Configure the HTTP request pipeline
// ------------------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

