using myModels;
using myModels.Interfaces;
using myServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi.Models;
using FileServices;
using FileServices.Interface;
using Login.Interfaces;
using Login.service;

// using pizza2.Login;
using myPizzaStore.Login;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IpizzaManneger, pizzservice>();
builder.Services.AddSingleton<IWorker, WorkerService>();
builder.Services.AddSingleton<IFileService<urriesPizza>, ReadWrite<urriesPizza>>();
builder.Services.AddSingleton<IFileService<Worker>, ReadWrite<Worker>>();
builder.Services.AddSingleton<ILoginService, loginService>();
builder.Services.AddSingleton<IFileService<orders>>(new ReadWrite<orders>());
builder.Services.AddScoped<orderManneger, orderServices>();
// builder.Services.AddSingleton<FileService<urriesPizza>>(new ReadWrite<urriesPizza>(@"H:\API\MyProject\pizza.json"));
// builder.Services.AddScoped<orderManneger, 
builder.Services
      .AddAuthentication(options =>
      {
          options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
      })
      .AddJwtBearer(cfg =>
      {
          cfg.RequireHttpsMetadata = false;
          cfg.TokenValidationParameters = tokenPizza.GetTokenValidationParameters();
      });

builder.Services.AddAuthorization(cfg =>
{
    cfg.AddPolicy("Admin", policy => policy.RequireClaim("role", "Admin"));
    cfg.AddPolicy("SuperWorker", policy => policy.RequireClaim("role", "Admin", "SuperWorker"));
});

builder.Services.AddSwaggerGen(c =>
       {
           c.SwaggerDoc("v1", new OpenApiInfo { Title = "FBI", Version = "v1" });
           c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
           {
               In = ParameterLocation.Header,
               Description = "Please enter JWT with Bearer into field",
               Name = "Authorization",
               Type = SecuritySchemeType.ApiKey
           });
           c.AddSecurityRequirement(new OpenApiSecurityRequirement {
                { new OpenApiSecurityScheme
                        {
                         Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer"}
                        },
                    new string[] {}
                }
                       });
       });


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
if (app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error-development");
}
else
{
    app.UseExceptionHandler("/error");
}


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
app.UseDefaultFiles();
app.UseStaticFiles();
app.Use(async (context, next) =>
{
    await context.Response.WriteAsync("Before Invoke from 2nd app.Use()\n");
    await next();
    await context.Response.WriteAsync("Aftewr Invoke from 2nd app.Use()\n");
});