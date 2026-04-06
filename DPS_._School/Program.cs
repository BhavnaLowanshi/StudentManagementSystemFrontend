//using DPS_._School.Components;

//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.
//builder.Services.AddRazorComponents()
//    .AddInteractiveServerComponents();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Error", createScopeForErrors: true);
//    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//    app.UseHsts();
//}
//app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
//app.UseHttpsRedirection();

//app.UseAntiforgery();

//app.MapStaticAssets();
//app.MapRazorComponents<App>()
//    .AddInteractiveServerRenderMode();

//app.Run();





using DPS_._School.Components;


var builder = WebApplication.CreateBuilder(args);

// Razor Components
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

//builder.Services.AddDbContext<LoginModelContext>(
//    options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("LoginModelContext") ?? throw new InvalidOperationException("Connection string 'LoginModelContext' not found.")));

//builder.Services.AddScoped<>();

//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowBlazor",
//        policy =>
//        {
//            policy.AllowAnyOrigin()
//                  .AllowAnyHeader()
//                  .AllowAnyMethod();
//        });
//});

// ✅ HttpClient with API base URL
builder.Services.AddHttpClient("API", client =>
{
    //client.BaseAddress = new Uri("https://localhost:5001/");
    client.BaseAddress = new Uri("https://localhost:44353/");
    // 👆 yaha tumhara backend API ka URL aayega
});


// Default HttpClient injection
builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IHttpClientFactory>().CreateClient("API"));

var app = builder.Build();

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found");
app.UseStaticFiles();
app.UseHttpsRedirection();
app.UseAntiforgery();

//app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

