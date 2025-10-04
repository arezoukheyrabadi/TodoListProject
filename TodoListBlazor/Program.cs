using MudBlazor.Services;
using TodoListBlazor.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// MudBlazor services (Dialog, Snackbar, Breakpoint)
builder.Services.AddMudServices();

var app = builder.Build();

// HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Status code pages for NotFound
app.UseStatusCodePagesWithReExecute("/not-found");

// Blazor hub and fallback
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
