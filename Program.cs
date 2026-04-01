using api.Data;
using api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//(Setup CORS (React connection))
//This allows your React app to call your backend.
builder.Services.AddCors(options =>
{ //Creates a policy named:"AllowReactApp"
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173") //Only allow requests from: React app (localhost:5173)
              .AllowAnyHeader() //Allow any HTTP headers (example: Content-Type, Authorization)
              .AllowAnyMethod(); //Allow all methods: GET, POST, PUT, DELETE
    });
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<markservice>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection();

app.UseCors("AllowReactApp"); //Activates the policy we created

app.UseAuthorization();

app.MapControllers();

app.Run();