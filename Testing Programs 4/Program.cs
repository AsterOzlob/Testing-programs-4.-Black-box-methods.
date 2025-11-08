using ChordMethodTesting.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Регистрация сервисов
builder.Services.AddScoped<ReferenceChordMethodService>();
builder.Services.AddScoped<ActualChordMethodService>();
builder.Services.AddScoped<ITestDataGenerator, BoundaryValueTestGenerator>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();