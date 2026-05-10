using MassTransit;
using Microsoft.EntityFrameworkCore;
using Suppy.Core.Data;
using Suppy.Core.Data.Entities;
using Suppy.Core.Models;

public class ProductUpdateConsumer : IConsumer<ProductUpdateMessage> {
    private readonly AppDbContext _db;

    public ProductUpdateConsumer(AppDbContext db)   {
        _db = db;
    }

    public async Task Consume(ConsumeContext<ProductUpdateMessage> context) {
        var msg = context.Message;

        // 1. Idempotency Check 
        if (await _db.ProcessedBatches.AnyAsync(b => b.BatchId == msg.BatchId))
            return;

        // 2. Data Consistency: Process items
        foreach (var item in msg.Items) {
            var product = await _db.Products
                .FirstOrDefaultAsync(p => p.ItemId == item.ItemId && p.TenantId == msg.TenantId);

            if (product != null) {
                product.Price = item.Price;
                product.Stock = item.Stock;
            } else {
                _db.Products.Add(new Product {
                    TenantId = msg.TenantId,
                    ItemId = item.ItemId,
                    Price = item.Price,
                    Stock = item.Stock
                });
            }
        }

        // 3. Mark batch as processed
        _db.ProcessedBatches.Add(new ProcessedBatch { BatchId = msg.BatchId });
        await _db.SaveChangesAsync();
    }
}