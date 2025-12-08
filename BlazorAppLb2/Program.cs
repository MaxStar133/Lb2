using BlazorAppLb3.Components;
using BlazorAppLb3.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHttpClient<FileService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7063/");
});

builder.Services.AddHttpClient<FolderService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7063/");
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();


app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();