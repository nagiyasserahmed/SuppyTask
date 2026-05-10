using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Suppy.Core.Models;
namespace Suppy.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase {
    private readonly IPublishEndpoint _publishEndpoint;

    public ProductsController(IPublishEndpoint publishEndpoint) {
        _publishEndpoint = publishEndpoint;
    }

    [HttpPost("batch-update")]
    public async Task<IActionResult> BatchUpdate([FromBody] ProductUpdateMessage request) {
        if (string.IsNullOrEmpty(request.TenantId) || !request.Items.Any()) 
            return BadRequest("Invalid tenant or empty items list.");

        // To ensure idempotency.
        request.BatchId ??= Guid.NewGuid().ToString();

        await _publishEndpoint.Publish(request);

        return Accepted(new { BatchId = request.BatchId }); // 202 Accepted
    }
}