using MassTransit;
using Microsoft.EntityFrameworkCore;
using Suppy.Core.Data;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure MassTransit Consumer
builder.Services.AddMassTransit(x =>
{
    // Register the Consumer class
    x.AddConsumer<ProductUpdateConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/");

        // Specific queue for product updates
        cfg.ReceiveEndpoint("product-update-queue", e =>
        {
            // Retry Policy 
            e.UseMessageRetry(r => r.Interval(3, TimeSpan.FromSeconds(5)));
            
            e.ConfigureConsumer<ProductUpdateConsumer>(context);
        });
    });
});

var host = builder.Build();

// Ensure the database is created before the worker starts
using (var scope = host.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

await host.RunAsync();