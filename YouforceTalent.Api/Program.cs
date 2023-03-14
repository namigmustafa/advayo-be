using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using YouforceTalent.Data.AppDbContext;
using YouforceTalent.Data.Interfaces.Repositories;
using YouforceTalent.Data.Interfaces.UnitOfWorks;
using YouforceTalent.Data.Repositoris;
using YouforceTalent.Data.UnitOfWorks;
using YouforceTalent.Application.Services;
using YouforceTalent.Application.Interfaces.Services;
using YouforceTalent.Application.Mapping;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped(typeof(IService<>), typeof(Service<>));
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
