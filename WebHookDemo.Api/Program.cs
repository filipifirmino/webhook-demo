using Microsoft.EntityFrameworkCore;
using WebHookDemo.Application.Services;
using WebHookDemo.Domain.Interfaces;
using WebHookDemo.Infrastructure.Context;
using WebHookDemo.Infrastructure.Respositores;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))); // ex: Postgres

//DI
builder.Services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
builder.Services.AddScoped<IOutboxRepository, OutboxRepository>();
builder.Services.AddScoped<SubscriptionService>();
builder.Services.AddScoped<EventPublisherService>();

builder.Services.AddControllers();
var app = builder.Build();
app.MapControllers();
app.Run();

