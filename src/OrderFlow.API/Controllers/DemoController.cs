using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace OrderFlow.API.Controllers;

[ApiController, AllowAnonymous, Route("api/demo")]
public sealed class DemoController : ControllerBase
{
    private static readonly DateTime Now = DateTime.UtcNow;
    private static readonly Guid CustomerOne = Guid.Parse("10000000-0000-0000-0000-000000000001");
    private static readonly Guid CustomerTwo = Guid.Parse("10000000-0000-0000-0000-000000000002");
    private static readonly Guid CustomerThree = Guid.Parse("10000000-0000-0000-0000-000000000003");
    private static readonly Guid ProductOne = Guid.Parse("20000000-0000-0000-0000-000000000001");
    private static readonly Guid ProductTwo = Guid.Parse("20000000-0000-0000-0000-000000000002");
    private static readonly Guid ProductThree = Guid.Parse("20000000-0000-0000-0000-000000000003");
    private static readonly Guid ProductFour = Guid.Parse("20000000-0000-0000-0000-000000000004");
    private static readonly Guid OrderOne = Guid.Parse("30000000-0000-0000-0000-000000000001");
    private static readonly Guid OrderTwo = Guid.Parse("30000000-0000-0000-0000-000000000002");
    private static readonly Guid OrderThree = Guid.Parse("30000000-0000-0000-0000-000000000003");
    private static readonly Guid OrderFour = Guid.Parse("30000000-0000-0000-0000-000000000004");

    [HttpGet("dashboard")]
    public IActionResult Dashboard()
    {
        var customers = new[]
        {
            new { id = CustomerOne, name = "Northstar Books", email = "buyer-01@example.test", phone = (string?)null, createdAtUtc = Now.AddDays(-80) },
            new { id = CustomerTwo, name = "Maple & Loom", email = "buyer-02@example.test", phone = (string?)null, createdAtUtc = Now.AddDays(-52) },
            new { id = CustomerThree, name = "Cedar Supply", email = "buyer-03@example.test", phone = (string?)null, createdAtUtc = Now.AddDays(-21) }
        };

        var products = new[]
        {
            new { id = ProductOne, sku = "NB-104", name = "Field Notes Set", description = "Pocket notebooks in a linen wrap", price = 18.50m, stockOnHand = 42, availableStock = 36, isAvailable = true },
            new { id = ProductTwo, sku = "ML-208", name = "Woven Market Tote", description = "Everyday cotton carryall", price = 32.00m, stockOnHand = 27, availableStock = 23, isAvailable = true },
            new { id = ProductThree, sku = "CS-316", name = "Desk Lamp", description = "Warm task light with a ceramic base", price = 48.00m, stockOnHand = 18, availableStock = 15, isAvailable = true },
            new { id = ProductFour, sku = "NB-411", name = "Reading Journal", description = "A guided journal for book notes", price = 15.00m, stockOnHand = 4, availableStock = 4, isAvailable = true }
        };

        var orders = new[]
        {
            new { id = OrderOne, customerId = CustomerOne, status = 1, total = 52.00m, createdAtUtc = Now.AddHours(-4), items = new[] { new { productId = ProductOne, quantity = 2, unitPrice = 18.50m, lineTotal = 37.00m }, new { productId = ProductFour, quantity = 1, unitPrice = 15.00m, lineTotal = 15.00m } } },
            new { id = OrderTwo, customerId = CustomerTwo, status = 2, total = 48.00m, createdAtUtc = Now.AddDays(-1), items = new[] { new { productId = ProductThree, quantity = 1, unitPrice = 48.00m, lineTotal = 48.00m } } },
            new { id = OrderThree, customerId = CustomerThree, status = 4, total = 82.50m, createdAtUtc = Now.AddDays(-3), items = new[] { new { productId = ProductTwo, quantity = 2, unitPrice = 32.00m, lineTotal = 64.00m }, new { productId = ProductOne, quantity = 1, unitPrice = 18.50m, lineTotal = 18.50m } } },
            new { id = OrderFour, customerId = CustomerOne, status = 5, total = 15.00m, createdAtUtc = Now.AddDays(-5), items = new[] { new { productId = ProductFour, quantity = 1, unitPrice = 15.00m, lineTotal = 15.00m } } }
        };

        var analytics = new
        {
            orderCount = 3,
            sales = 182.50m,
            averageOrderValue = 60.83m,
            cancelledOrders = 1,
            popularProducts = new[]
            {
                new { productId = ProductOne, sku = "NB-104", name = "Field Notes Set", quantitySold = 3 },
                new { productId = ProductTwo, sku = "ML-208", name = "Woven Market Tote", quantitySold = 2 },
                new { productId = ProductThree, sku = "CS-316", name = "Desk Lamp", quantitySold = 1 }
            }
        };

        var transactions = new[]
        {
            new { id = Guid.Parse("40000000-0000-0000-0000-000000000001"), productId = ProductOne, type = 0, quantity = 20, reference = "Opening demo stock", createdAtUtc = Now.AddDays(-18) },
            new { id = Guid.Parse("40000000-0000-0000-0000-000000000002"), productId = ProductOne, type = 1, quantity = 3, reference = "Demo order", createdAtUtc = Now.AddHours(-4) },
            new { id = Guid.Parse("40000000-0000-0000-0000-000000000003"), productId = ProductTwo, type = 0, quantity = 12, reference = "Opening demo stock", createdAtUtc = Now.AddDays(-11) },
            new { id = Guid.Parse("40000000-0000-0000-0000-000000000004"), productId = ProductFour, type = 0, quantity = 4, reference = "Opening demo stock", createdAtUtc = Now.AddDays(-6) }
        };

        var orderHistory = new Dictionary<Guid, object[]>
        {
            [OrderOne] = [new { status = 0, changedAtUtc = Now.AddHours(-5) }, new { status = 1, changedAtUtc = Now.AddHours(-4) }],
            [OrderTwo] = [new { status = 0, changedAtUtc = Now.AddDays(-1).AddHours(-2) }, new { status = 1, changedAtUtc = Now.AddDays(-1).AddHours(-1) }, new { status = 2, changedAtUtc = Now.AddDays(-1) }],
            [OrderThree] = [new { status = 0, changedAtUtc = Now.AddDays(-4) }, new { status = 1, changedAtUtc = Now.AddDays(-3).AddHours(-4) }, new { status = 2, changedAtUtc = Now.AddDays(-3).AddHours(-2) }, new { status = 3, changedAtUtc = Now.AddDays(-3).AddHours(-1) }, new { status = 4, changedAtUtc = Now.AddDays(-3) }],
            [OrderFour] = [new { status = 0, changedAtUtc = Now.AddDays(-6) }, new { status = 5, changedAtUtc = Now.AddDays(-5) }]
        };

        return Ok(new { customers, products, orders, analytics, transactions, orderHistory });
    }
}
