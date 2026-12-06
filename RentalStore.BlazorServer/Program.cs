using Blazored.Toast;
using Blazored.Toast.Services;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.EntityFrameworkCore;
using NLog;
using NLog.Web;
using RentalStore.Application.Mappings;
using RentalStore.Application.Services;
using RentalStore.Application.Validators;
using RentalStore.BlazorServer.Services;
using RentalStore.Domain.Interfaces;
using RentalStore.Infrastructure;
using RentalStore.Infrastructure.Repositories;
using RentalStore.SharedKernel.Dto;

var logger = NLog.LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();
logger.Debug("init main");

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Prices are in PLN; do not depend on the host/container culture.
    var culture = (System.Globalization.CultureInfo)new System.Globalization.CultureInfo("en-US").Clone();
    culture.NumberFormat.CurrencySymbol = "PLN";
    culture.NumberFormat.CurrencyPositivePattern = 3; // "200.00 PLN"
    System.Globalization.CultureInfo.DefaultThreadCurrentCulture = culture;
    System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = culture;

    builder.Services.AddRazorPages();
    builder.Services.AddServerSideBlazor();
    builder.Services.AddBlazoredToast();

    builder.Services.AddAutoMapper(typeof(RentalStoreMappingProfile));

    var sqliteConnectionString = builder.Configuration.GetConnectionString("RentalStore")
        ?? $"Data Source={Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RentalStore.db")}";
    builder.Services.AddDbContext<RentalStoreDbContext>(options =>
        options.UseSqlite(sqliteConnectionString));


    builder.Services.AddScoped<IRentalStoreUnitOfWork, RentalStoreUnitOfWork>();
    builder.Services.AddScoped<IEquipmentRepository, EquipmentRepository>();
    builder.Services.AddScoped<IRentalRepository, RentalRepository>();
    builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

    builder.Services.AddScoped(sp => new DataSeeder(
        sp.GetRequiredService<RentalStoreDbContext>(),
        builder.Configuration["Seed:ImageBaseUrl"]));
    builder.Services.AddScoped<IEquipmentService, EquipmentService>();
    builder.Services.AddScoped<IRentalService, RentalService>();
    builder.Services.AddScoped<ICategoryService, CategoryService>();
    builder.Services.AddScoped<IFileService, FileService>();
    builder.Services.AddScoped<IToastService, ToastService>();

    builder.Services.AddScoped<IValidator<CreateRentalDto>, RegisterCreateRentalDtoValidator>();
    builder.Services.AddScoped<IValidator<UpdateRentalDto>, RegisterUpdateRentalDtoValidator>();
    builder.Services.AddScoped<IValidator<EquipmentDto>, EquipmentDtoValidator>();
    builder.Services.AddScoped<IValidator<CategoryDto>, CategoryDtoValidator>();

    builder.Services.AddFluentValidationAutoValidation();

    var app = builder.Build();

    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Error");
        app.UseHsts();
    }

    // Admin panel and Web API share one SQLite file. When both run together (docker-compose)
    // only the API seeds it (Seed__Enabled=false here) to avoid inserting demo data twice.
    if (app.Configuration.GetValue("Seed:Enabled", true))
    {
        using var scope = app.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<DataSeeder>().Seed();
    }

    app.UseHttpsRedirection();

    app.UseStaticFiles();

    app.UseRouting();

    app.MapBlazorHub();
    app.MapFallbackToPage("/_Host");

    app.Run();
}
catch (Exception exception)
{
    logger.Error(exception, "Stopped program because of exception");
    throw;
}
finally
{
    NLog.LogManager.Shutdown();
}
