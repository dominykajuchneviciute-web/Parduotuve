using EShop.Api.Data;
using EShop.Api.DTO.Shipments;
using EShop.Api.Enum;
using EShop.Api.Models.Items;
using EShop.Api.Services;
using Microsoft.AspNetCore.Identity;

namespace EShop.Api.UnitTests.Services;

public class ShipmentServiceTests
{
    private static async Task<(AppDbContext Context, ShipmentService Service)> CreateSeededServiceAsync()
    {
        var context = TestHelpers.CreateInMemoryContext();
        context.Users.AddRange(
            new IdentityUser { Id = "sender-1" },
            new IdentityUser { Id = "receiver-1" });
        context.Items.Add(new Clothing { Id = 1, Name = "Batai", OwnerId = "sender-1" });
        await context.SaveChangesAsync();

        return (context, new ShipmentService(context));
    }

    private static CreateShipmentRequest ValidRequest(int itemId = 1, string receiverId = "receiver-1") =>
        new(itemId, receiverId, DeliveryMethod.ParcelLocker, "Petras", "+37061111111", "Kaunas");

    [Fact]
    public async Task CreateAsync_ValidData_CreatesShipment()
    {
        var (context, service) = await CreateSeededServiceAsync();
        await using var _ = context;

        var result = await service.CreateAsync("sender-1", ValidRequest());

        Assert.Equal(ShipmentStatus.Created, result.Status);
        Assert.Equal("Batai", result.ItemName);
    }

    [Theory]
    [InlineData("", "+37061111111", "Kaunas", "receiver-1")]
    [InlineData("Petras", "+37061111111", "Kaunas", "sender-1")]
    public async Task CreateAsync_InvalidInput_ThrowsArgumentException(string name, string phone, string dest, string receiverId)
    {
        await using var context = TestHelpers.CreateInMemoryContext();
        var service = new ShipmentService(context);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync("sender-1", new CreateShipmentRequest(1, receiverId, DeliveryMethod.Courier, name, phone, dest)));
    }

    [Fact]
    public async Task CreateAsync_BusinessRuleViolations_ThrowsExpectedExceptions()
    {
        var (context, service) = await CreateSeededServiceAsync();
        await using var _ = context;

        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.CreateAsync("sender-1", ValidRequest(itemId: 999)));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.CreateAsync("sender-1", ValidRequest(receiverId: "unknown")));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => service.CreateAsync("hacker", ValidRequest()));

        await service.CreateAsync("sender-1", ValidRequest());
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync("sender-1", ValidRequest()));
    }

    [Fact]
    public async Task GetMyShipmentsAndGetById_FiltersByParticipant()
    {
        var (context, service) = await CreateSeededServiceAsync();
        await using var _ = context;

        var created = await service.CreateAsync("sender-1", ValidRequest());

        Assert.Single(await service.GetMyShipmentsAsync("sender-1"));
        Assert.Single(await service.GetMyShipmentsAsync("receiver-1"));
        Assert.Empty(await service.GetMyShipmentsAsync("stranger"));

        Assert.NotNull(await service.GetByIdAsync(created.Id, "receiver-1"));
        Assert.Null(await service.GetByIdAsync(created.Id, "stranger"));
    }

    [Fact]
    public async Task MarkAsShippedAsync_GeneratesOrPreservesTrackingCode()
    {
        var (context, service) = await CreateSeededServiceAsync();
        await using var _ = context;

        var s1 = await service.CreateAsync("sender-1", ValidRequest());
        var shipped1 = await service.MarkAsShippedAsync(s1.Id, "sender-1", null);
        Assert.Equal(ShipmentStatus.Shipped, shipped1.Status);
        Assert.StartsWith("LT", shipped1.TrackingCode);

        context.Items.Add(new Clothing { Id = 2, Name = "Striukė", OwnerId = "sender-1" });
        await context.SaveChangesAsync();
        var s2 = await service.CreateAsync("sender-1", ValidRequest(itemId: 2));
        var shipped2 = await service.MarkAsShippedAsync(s2.Id, "sender-1", "DPD-123");
        Assert.Equal("DPD-123", shipped2.TrackingCode);
    }

    [Fact]
    public async Task CancelAsync_CreatedAllowsRecreate_ShippedThrows()
    {
        var (context, service) = await CreateSeededServiceAsync();
        await using var _ = context;

        var s1 = await service.CreateAsync("sender-1", ValidRequest());
        await service.CancelAsync(s1.Id, "sender-1");
        Assert.Equal(ShipmentStatus.Cancelled, (await service.GetByIdAsync(s1.Id, "sender-1"))!.Status);

        var s2 = await service.CreateAsync("sender-1", ValidRequest());
        await service.MarkAsShippedAsync(s2.Id, "sender-1", "LT999");

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CancelAsync(s2.Id, "sender-1"));
    }
}