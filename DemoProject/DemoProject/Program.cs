using DemoProject.Components;
using DemoProject.Repositories;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseStaticWebAssets(); 

builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();
    

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IUniversityRepository, UniversityRepository>();
builder.Services.AddScoped<IIncomeRepository, IncomeRepository>();
builder.Services.AddScoped<IUniversityDepartmentRepository, UniversityDepartmentRepository>();

var frontendUrl = builder.Configuration["FrontendUrl"] ?? "http://localhost:5000";

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(frontendUrl)
});
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}

app.UseHttpsRedirection();

app.UseStaticFiles(); 

app.MapStaticAssets();

app.UseAntiforgery(); 

app.MapControllers(); 

app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(DemoProject.Client._Imports).Assembly);

app.Run();