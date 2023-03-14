using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using YouforceTalent.Application.Interfaces.Services;
using YouforceTalent.Application.Mapping;
using YouforceTalent.Application.Services;
using YouforceTalent.MasterData.Interfaces.Repositories;
using YouforceTalent.MasterData.Interfaces.UnitOfWorks;
using YouforceTalent.MasterData.Repositories;
using YouforceTalent.TenantData.AppDbContext;
using YouforceTalent.TenantData.Interfaces.Repositories;
using YouforceTalent.TenantData.Interfaces.UnitOfWorks;
using YouforceTalent.TenantData.Repositoris;
using YouforceTalent.TenantData.UnitOfWorks;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();

builder.Services.AddScoped<IMasterUnitOfWork, IMasterUnitOfWork>();
builder.Services.AddScoped(typeof(IMasterGenericRepository<>), typeof(MasterGenericRepository<>));
builder.Services.AddScoped(typeof(IMasterService<>), typeof(IMasterService<>));

builder.Services.AddScoped<ITenantUnitOfWork, TenantUnitOfWork>();
builder.Services.AddScoped(typeof(ITenantGenericRepository<>), typeof(TenantGenericRepository<>));
builder.Services.AddScoped(typeof(ITenantService<>), typeof(TenantService<>));
builder.Services.AddAutoMapper(typeof(MapProfile));

builder.Services.AddDbContext<TenantDbContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("MasterDbConnection"), x =>
    {
        x.MigrationsAssembly(Assembly.GetAssembly(typeof(AppContext)).GetName().Name);
    });
});

var app = builder.Build();

if(app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHealthChecks("/api/youforce-talent-alive", new HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        await context.Response.WriteAsync("OK");
    }
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
