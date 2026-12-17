using AuthPracticing.Models.Context;
using AuthPracticing.Repositories;
using AuthPracticing.Security.Default;
using AuthPracticing.Security.DynamicRole;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System.Drawing.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContextPool<AuthPracticingDbContext>(options =>
     {
         options.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
     });
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
    {
        options.Password.RequiredUniqueChars = 0;
        options.User.RequireUniqueEmail = true;
        options.SignIn.RequireConfirmedAccount = false;
        options.SignIn.RequireConfirmedEmail = false;
        options.SignIn.RequireConfirmedPhoneNumber = false;

        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 6;
    }).AddEntityFrameworkStores<AuthPracticingDbContext>()
    .AddDefaultTokenProviders();
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IMessageSender, MessageSender>();
builder.Services.AddScoped<IAuthorizationHandler, DynamicRoleHandler>();
builder.Services.AddDataProtection();
builder.Services.AddTransient<IUtilities, Utilities>();
builder.Services.AddAuthentication()
    .AddGoogle(options =>
    {
        options.ClientId = builder.Configuration["Authentication:Google:ClientId"];
        options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
    });
builder.Services.AddAuthorization(option =>
{
    option.AddPolicy("EmployeeList", policy => policy.RequireClaim(ClaimTypeStore.EmployeeList));

    option.AddPolicy("ClaimOrRole", policy =>
    {
        policy.RequireAssertion(context =>
        context.User.HasClaim(ClaimTypeStore.EmployeeDetail, true.ToString()) || context.User.IsInRole("Admin")
        );
    });
    option.AddPolicy("ClaimHandler", policy =>
    {
        policy.Requirements.Add(new ClaimRequirement(ClaimTypeStore.EmployeeDetail, true.ToString()));
    });
    option.AddPolicy("DynamicRole",
      policy =>
      {
        policy.Requirements.Add(new DynamicRoleRequirement());
      });
    });
    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Home/Error");
        // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
        app.UseHsts();
    }

    app.UseHttpsRedirection();
    app.UseRouting();
    app.MapStaticAssets();
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
        .WithStaticAssets();


    app.Run();


