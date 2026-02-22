var builder = WebApplication.CreateBuilder(args);

// CORS ayarı - Angular'ın erişebilmesi için
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowAngular");

// Basit login endpoint
app.MapPost("/api/login", (LoginModel model) =>
{
    // Basit kontrol - gerçek projede veritabanı kullanılır
    if (model.Email == "t" && model.Password == "1234")
    {
        return Results.Ok(new { message = "Giriş başarılı!", user = model.Email });
    }

    return Results.BadRequest(new { message = "Email veya şifre hatalı!" });
});

app.Run();

// Login için kullanılan model
public class LoginModel
{
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}
