using CampusMvc.Services;

var builder = WebApplication.CreateBuilder(args);

// Register MVC services and the in-memory singleton store (Slides 10, 13, 18)
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<IStudentStore, DemoStudentStore>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Students}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
