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
    private static readonly Guid CustomerFour = Guid.Parse("10000000-0000-0000-0000-000000000004");
    private static readonly Guid CustomerFive = Guid.Parse("10000000-0000-0000-0000-000000000005");
    private static readonly Guid CustomerSix = Guid.Parse("10000000-0000-0000-0000-000000000006");
    private static readonly Guid ProductOne = Guid.Parse("20000000-0000-0000-0000-000000000001");
    private static readonly Guid ProductTwo = Guid.Parse("20000000-0000-0000-0000-000000000002");
    private static readonly Guid ProductThree = Guid.Parse("20000000-0000-0000-0000-000000000003");
    private static readonly Guid ProductFour = Guid.Parse("20000000-0000-0000-0000-000000000004");
    private static readonly Guid ProductFive = Guid.Parse("20000000-0000-0000-0000-000000000005");
    private static readonly Guid ProductSix = Guid.Parse("20000000-0000-0000-0000-000000000006");
    private static readonly Guid ProductSeven = Guid.Parse("20000000-0000-0000-0000-000000000007");
    private static readonly Guid ProductEight = Guid.Parse("20000000-0000-0000-0000-000000000008");
    private static readonly Guid OrderOne = Guid.Parse("30000000-0000-0000-0000-000000000001");
    private static readonly Guid OrderTwo = Guid.Parse("30000000-0000-0000-0000-000000000002");
    private static readonly Guid OrderThree = Guid.Parse("30000000-0000-0000-0000-000000000003");
    private static readonly Guid OrderFour = Guid.Parse("30000000-0000-0000-0000-000000000004");
    private static readonly Guid OrderFive = Guid.Parse("30000000-0000-0000-0000-000000000005");
    private static readonly Guid OrderSix = Guid.Parse("30000000-0000-0000-0000-000000000006");
    private static readonly Guid OrderSeven = Guid.Parse("30000000-0000-0000-0000-000000000007");
    private static readonly Guid OrderEight = Guid.Parse("30000000-0000-0000-0000-000000000008");

    [HttpGet("login-hint")]
    public IActionResult LocalLoginHint([FromServices] IConfiguration configuration)
    {
        if (!configuration.GetValue<bool>("Demo:ShowLocalLoginHint")) return NoContent();
        var email = configuration["BootstrapAdmin:Email"];
        var password = configuration["BootstrapAdmin:Password"];
        return string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)
            ? NoContent()
            : Ok(new { email, password });
    }

    [HttpGet("dashboard")]
    public IActionResult Dashboard()
    {
        var extraCustomerNames = new[]
        {
            "Alder & Ash", "Mica House", "Blue Finch Studio", "Sunday Supply", "Foxglove Press", "Golden Hour Market",
            "Little Harbor Co.", "Paper Moon Goods", "Wild Fern Workshop", "Copperline Design", "Moss & Mineral",
            "Cloverfield Kitchen", "Atlas Threadworks", "Poppyseed Books", "Fable & Form", "Quiet River Home",
            "Goodland Ceramics", "Olive Street Market", "Evergreen Atelier", "Brightwell Stationery",
            "Hearthside Collective", "Marigold Mercantile", "Westward Objects", "Kindred Table Co."
        };
        var customers = new[]
        {
            new { id = CustomerOne, name = "Northstar Books", email = "buyer-01@example.test", phone = (string?)null, createdAtUtc = Now.AddDays(-80) },
            new { id = CustomerTwo, name = "Maple & Loom", email = "buyer-02@example.test", phone = (string?)null, createdAtUtc = Now.AddDays(-52) },
            new { id = CustomerThree, name = "Cedar Supply", email = "buyer-03@example.test", phone = (string?)null, createdAtUtc = Now.AddDays(-21) },
            new { id = CustomerFour, name = "Juniper Studio", email = "buyer-04@example.test", phone = (string?)null, createdAtUtc = Now.AddDays(-16) },
            new { id = CustomerFive, name = "Harbor Goods", email = "buyer-05@example.test", phone = (string?)null, createdAtUtc = Now.AddDays(-9) },
            new { id = CustomerSix, name = "Morrow & Pine", email = "buyer-06@example.test", phone = (string?)null, createdAtUtc = Now.AddDays(-2) }
        }.Concat(Enumerable.Range(7, extraCustomerNames.Length).Select(index =>
        {
            var offset = index - 7;
            return new
            {
                id = Guid.Parse($"10000000-0000-0000-0000-{index:D12}"),
                name = extraCustomerNames[offset],
                email = $"buyer-{index:D2}@example.test",
                phone = offset % 4 == 0 ? null : $"+1 (415) 555-01{index:D2}",
                createdAtUtc = Now.AddDays(-(offset * 3 + 4))
            };
        })).ToArray();

        var extraProductNames = new[]
        {
            "Canvas Tool Roll", "Brass Bookend Pair", "Alder Serving Board", "Stoneware Bud Vase", "Cedar Incense Holder",
            "Ribbed Glass Pitcher", "Wool Throw Blanket", "Leather Cable Wraps", "Linen Table Runner", "Recycled Paper Desk Pad",
            "Maple Recipe Box", "Copper Plant Mister", "Travel Sketchbook", "Bamboo Tea Tray", "Saffron Ceramic Bowl",
            "Wool Felt Coasters", "Oak Picture Ledge", "Hand-poured Room Spray", "Cotton Workshop Apron", "Foldable Reading Stand",
            "Porcelain Match Striker", "Walnut Pen Cup", "Botanical Print Set", "Cork Storage Basket"
        };
        var products = new[]
        {
            new { id = ProductOne, sku = "NB-104", name = "Field Notes Set", description = "Pocket notebooks in a linen wrap", price = 18.50m, stockOnHand = 42, availableStock = 36, isAvailable = true },
            new { id = ProductTwo, sku = "ML-208", name = "Woven Market Tote", description = "Everyday cotton carryall", price = 32.00m, stockOnHand = 27, availableStock = 23, isAvailable = true },
            new { id = ProductThree, sku = "CS-316", name = "Desk Lamp", description = "Warm task light with a ceramic base", price = 48.00m, stockOnHand = 18, availableStock = 15, isAvailable = true },
            new { id = ProductFour, sku = "NB-411", name = "Reading Journal", description = "A guided journal for book notes", price = 15.00m, stockOnHand = 4, availableStock = 4, isAvailable = true },
            new { id = ProductFive, sku = "JS-502", name = "Hand-thrown Planter", description = "Small-batch stoneware planter", price = 38.00m, stockOnHand = 12, availableStock = 12, isAvailable = true },
            new { id = ProductSix, sku = "HG-607", name = "Speckled Ceramic Cup", description = "Glazed stoneware cup, sold individually", price = 22.00m, stockOnHand = 16, availableStock = 14, isAvailable = true },
            new { id = ProductSeven, sku = "MP-714", name = "Oak Desk Organizer", description = "Compact organizer in natural oak", price = 64.00m, stockOnHand = 15, availableStock = 14, isAvailable = true },
            new { id = ProductEight, sku = "HG-825", name = "Evening Candle Set", description = "Two botanical wax candles", price = 27.50m, stockOnHand = 30, availableStock = 27, isAvailable = true }
        }.Concat(Enumerable.Range(9, extraProductNames.Length).Select(index =>
        {
            var offset = index - 9;
            var stock = 6 + offset * 7 % 39;
            var reserved = offset * 3 % Math.Min(5, stock + 1);
            return new
            {
                id = Guid.Parse($"20000000-0000-0000-0000-{index:D12}"),
                sku = $"RF-{index:D3}",
                name = extraProductNames[offset],
                description = $"Small-batch {extraProductNames[offset].ToLowerInvariant()} for everyday use",
                price = Math.Round(12.00m + (offset * 7.35m % 80.00m), 2),
                stockOnHand = stock,
                availableStock = stock - reserved,
                isAvailable = offset % 7 != 0
            };
        })).ToArray();

        var extraOrders = Enumerable.Range(9, 24).Select(index =>
        {
            var offset = index - 9;
            var customer = customers[(offset * 7 + 3) % customers.Length];
            var firstProduct = products[(offset * 3 + 2) % products.Length];
            var secondProduct = products[(offset * 5 + 7) % products.Length];
            var firstQuantity = offset % 3 + 1;
            var secondQuantity = offset % 2 + 1;
            var items = new[]
            {
                new { productId = firstProduct.id, quantity = firstQuantity, unitPrice = firstProduct.price, lineTotal = firstProduct.price * firstQuantity },
                new { productId = secondProduct.id, quantity = secondQuantity, unitPrice = secondProduct.price, lineTotal = secondProduct.price * secondQuantity }
            };
            return new
            {
                id = Guid.Parse($"30000000-0000-0000-0000-{index:D12}"),
                customerId = customer.id,
                status = offset % 6,
                total = items.Sum(item => item.lineTotal),
                createdAtUtc = Now.AddDays(-(offset % 28)).AddHours(-(offset * 3 % 24)),
                items
            };
        }).ToArray();

        var orders = new[]
        {
            new { id = OrderOne, customerId = CustomerOne, status = 1, total = 52.00m, createdAtUtc = Now.AddHours(-4), items = new[] { new { productId = ProductOne, quantity = 2, unitPrice = 18.50m, lineTotal = 37.00m }, new { productId = ProductFour, quantity = 1, unitPrice = 15.00m, lineTotal = 15.00m } } },
            new { id = OrderTwo, customerId = CustomerTwo, status = 2, total = 48.00m, createdAtUtc = Now.AddDays(-1), items = new[] { new { productId = ProductThree, quantity = 1, unitPrice = 48.00m, lineTotal = 48.00m } } },
            new { id = OrderThree, customerId = CustomerThree, status = 4, total = 82.50m, createdAtUtc = Now.AddDays(-3), items = new[] { new { productId = ProductTwo, quantity = 2, unitPrice = 32.00m, lineTotal = 64.00m }, new { productId = ProductOne, quantity = 1, unitPrice = 18.50m, lineTotal = 18.50m } } },
            new { id = OrderFour, customerId = CustomerOne, status = 5, total = 15.00m, createdAtUtc = Now.AddDays(-5), items = new[] { new { productId = ProductFour, quantity = 1, unitPrice = 15.00m, lineTotal = 15.00m } } },
            new { id = OrderFive, customerId = CustomerFour, status = 0, total = 44.00m, createdAtUtc = Now.AddHours(-8), items = new[] { new { productId = ProductSix, quantity = 2, unitPrice = 22.00m, lineTotal = 44.00m } } },
            new { id = OrderSix, customerId = CustomerFive, status = 3, total = 78.00m, createdAtUtc = Now.AddDays(-2), items = new[] { new { productId = ProductOne, quantity = 1, unitPrice = 18.50m, lineTotal = 18.50m }, new { productId = ProductTwo, quantity = 1, unitPrice = 32.00m, lineTotal = 32.00m }, new { productId = ProductEight, quantity = 1, unitPrice = 27.50m, lineTotal = 27.50m } } },
            new { id = OrderSeven, customerId = CustomerSix, status = 1, total = 91.50m, createdAtUtc = Now.AddDays(-2).AddHours(-5), items = new[] { new { productId = ProductSeven, quantity = 1, unitPrice = 64.00m, lineTotal = 64.00m }, new { productId = ProductEight, quantity = 1, unitPrice = 27.50m, lineTotal = 27.50m } } },
            new { id = OrderEight, customerId = CustomerFour, status = 2, total = 55.00m, createdAtUtc = Now.AddDays(-1), items = new[] { new { productId = ProductEight, quantity = 2, unitPrice = 27.50m, lineTotal = 55.00m } } }
        }.Concat(extraOrders).ToArray();

        var completedOrders = orders.Where(order => order.status != 5).ToArray();
        var popularProducts = completedOrders
            .SelectMany(order => order.items)
            .GroupBy(item => item.productId)
            .Select(group =>
            {
                var product = products.First(item => item.id == group.Key);
                return new { productId = group.Key, product.sku, product.name, quantitySold = group.Sum(item => item.quantity) };
            })
            .OrderByDescending(product => product.quantitySold)
            .Take(6)
            .ToArray();
        var analytics = new
        {
            orderCount = completedOrders.Length,
            sales = completedOrders.Sum(order => order.total),
            averageOrderValue = completedOrders.Length == 0 ? 0m : Math.Round(completedOrders.Average(order => order.total), 2),
            cancelledOrders = orders.Count(order => order.status == 5),
            popularProducts
        };

        var transactions = new[]
        {
            new { id = Guid.Parse("40000000-0000-0000-0000-000000000001"), productId = ProductOne, type = 0, quantity = 20, reference = "Opening demo stock", createdAtUtc = Now.AddDays(-18) },
            new { id = Guid.Parse("40000000-0000-0000-0000-000000000002"), productId = ProductOne, type = 1, quantity = 3, reference = "Demo order", createdAtUtc = Now.AddHours(-4) },
            new { id = Guid.Parse("40000000-0000-0000-0000-000000000003"), productId = ProductTwo, type = 0, quantity = 12, reference = "Opening demo stock", createdAtUtc = Now.AddDays(-11) },
            new { id = Guid.Parse("40000000-0000-0000-0000-000000000004"), productId = ProductFour, type = 0, quantity = 4, reference = "Opening demo stock", createdAtUtc = Now.AddDays(-6) },
            new { id = Guid.Parse("40000000-0000-0000-0000-000000000005"), productId = ProductSix, type = 0, quantity = 16, reference = "Opening demo stock", createdAtUtc = Now.AddDays(-12) },
            new { id = Guid.Parse("40000000-0000-0000-0000-000000000006"), productId = ProductSix, type = 1, quantity = 2, reference = "Sample order", createdAtUtc = Now.AddHours(-8) },
            new { id = Guid.Parse("40000000-0000-0000-0000-000000000007"), productId = ProductSeven, type = 0, quantity = 15, reference = "Opening demo stock", createdAtUtc = Now.AddDays(-10) },
            new { id = Guid.Parse("40000000-0000-0000-0000-000000000008"), productId = ProductEight, type = 0, quantity = 30, reference = "Opening demo stock", createdAtUtc = Now.AddDays(-7) },
            new { id = Guid.Parse("40000000-0000-0000-0000-000000000009"), productId = ProductEight, type = 1, quantity = 3, reference = "Sample orders", createdAtUtc = Now.AddDays(-1) }
        }.Concat(products.Skip(8).Select((product, offset) => new
        {
            id = Guid.Parse($"40000000-0000-0000-0000-{offset + 10:D12}"),
            productId = product.id,
            type = 0,
            quantity = product.stockOnHand,
            reference = "Demo opening stock",
            createdAtUtc = Now.AddDays(-(offset % 20 + 1))
        })).ToArray();

        var orderHistory = new Dictionary<Guid, object[]>
        {
            [OrderOne] = [new { status = 0, changedAtUtc = Now.AddHours(-5) }, new { status = 1, changedAtUtc = Now.AddHours(-4) }],
            [OrderTwo] = [new { status = 0, changedAtUtc = Now.AddDays(-1).AddHours(-2) }, new { status = 1, changedAtUtc = Now.AddDays(-1).AddHours(-1) }, new { status = 2, changedAtUtc = Now.AddDays(-1) }],
            [OrderThree] = [new { status = 0, changedAtUtc = Now.AddDays(-4) }, new { status = 1, changedAtUtc = Now.AddDays(-3).AddHours(-4) }, new { status = 2, changedAtUtc = Now.AddDays(-3).AddHours(-2) }, new { status = 3, changedAtUtc = Now.AddDays(-3).AddHours(-1) }, new { status = 4, changedAtUtc = Now.AddDays(-3) }],
            [OrderFour] = [new { status = 0, changedAtUtc = Now.AddDays(-6) }, new { status = 5, changedAtUtc = Now.AddDays(-5) }],
            [OrderFive] = [new { status = 0, changedAtUtc = Now.AddHours(-8) }],
            [OrderSix] = [new { status = 0, changedAtUtc = Now.AddDays(-3) }, new { status = 1, changedAtUtc = Now.AddDays(-2).AddHours(-12) }, new { status = 2, changedAtUtc = Now.AddDays(-2).AddHours(-6) }, new { status = 3, changedAtUtc = Now.AddDays(-2) }],
            [OrderSeven] = [new { status = 0, changedAtUtc = Now.AddDays(-3) }, new { status = 1, changedAtUtc = Now.AddDays(-2).AddHours(-5) }],
            [OrderEight] = [new { status = 0, changedAtUtc = Now.AddDays(-2) }, new { status = 1, changedAtUtc = Now.AddDays(-1).AddHours(-8) }, new { status = 2, changedAtUtc = Now.AddDays(-1) }]
        };

        foreach (var order in extraOrders)
        {
            var historyStatuses = order.status == 5 ? new[] { 0, 5 } : Enumerable.Range(0, order.status + 1);
            orderHistory[order.id] = historyStatuses
                .Select((status, step) => (object)new { status, changedAtUtc = order.createdAtUtc.AddHours(step) })
                .ToArray();
        }

        return Ok(new { customers, products, orders, analytics, transactions, orderHistory });
    }
}
