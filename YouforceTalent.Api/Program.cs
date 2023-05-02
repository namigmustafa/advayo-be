using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YouforceTalent.API.Middlewares;
using YouforceTalent.Application.Interfaces.Services;
using YouforceTalent.Application.Mapping;
using YouforceTalent.Application.Services;
using YouforceTalent.Application.Validations;
using YouforceTalent.TenantData.AppDbContext;
using YouforceTalent.TenantData.Interfaces.Repositories;
using YouforceTalent.TenantData.Interfaces.UnitOfWorks;
using YouforceTalent.TenantData.Repositoris;
using YouforceTalent.TenantData.UnitOfWorks;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

//only for dev
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(x =>
    {
        x.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

builder.Services.AddFluentValidation(x => x.RegisterValidatorsFromAssemblyContaining<EmployeeDtoValidator>());

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();

//builder.Services.AddScoped<IMasterUnitOfWork, MasterUnitOfWork>();
//builder.Services.AddScoped(typeof(IMasterGenericRepository<>), typeof(MasterGenericRepository<>));

builder.Services.AddScoped<ITenantUnitOfWork, TenantUnitOfWork>();
builder.Services.AddScoped(typeof(ITenantGenericRepository<>), typeof(TenantGenericRepository<>));
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IReviewItemService, ReviewItemService>();
builder.Services.AddScoped<IReviewItemRepository, ReviewItemRepository>();

builder.Services.AddScoped<IEmploymentReviewRepository, EmploymentReviewRepository>();
builder.Services.AddScoped<IEmploymentReviewService, EmploymentReviewService>();

builder.Services.AddAutoMapper(typeof(MapProfile));

builder.Services.AddDbContext<TenantDbContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("TenantDbConnection"), x =>
    {
        x.MigrationsAssembly("YouforceTalent.TenantData");
    });
});

//builder.Services.AddDbContext<MasterDbContext>(option =>
//{
//    option.UseSqlServer(builder.Configuration.GetConnectionString("MasterDbConnection"), x =>
//    {
//        x.MigrationsAssembly(Assembly.GetAssembly(typeof(AppContext)).GetName().Name);
//    });
//});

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
app.UseCors();
app.UseHttpsRedirection();

app.UseCustomException();

app.UseAuthorization();

app.MapControllers();

app.Run();
