
// Створює об'єкт для налаштування вебзастосунку.
var builder = WebApplication.CreateBuilder(args);

// Додає сервіс Razor Pages для роботи зі сторінками.
builder.Services.AddRazorPages();

// Створює вебзастосунок на основі налаштувань.
var app = builder.Build();

// Налаштовує обробку HTTP-запитів.
if (!app.Environment.IsDevelopment())
{
    // Налаштовує сторінку обробки помилок.
    app.UseExceptionHandler("/Error");

    // Вмикає механізм безпечного з'єднання HSTS.
    app.UseHsts();
}

// Перенаправляє HTTP-запити на HTTPS.
app.UseHttpsRedirection();

// Вмикає маршрутизацію запитів.
app.UseRouting();

// Вмикає перевірку авторизації користувачів.
app.UseAuthorization();

// Створює кінцеву точку для перевірки роботи сервера.
app.MapGet("/ping", () => "CinemaSite is working!");

// Підключає статичні файли проєкту.
app.MapStaticAssets();

// Реєструє Razor Pages та їхні статичні ресурси.
app.MapRazorPages()
   .WithStaticAssets();

// Запускає вебзастосунок.
app.Run();
