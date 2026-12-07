using EShop.Api.Data;
using EShop.Api.DTO.Items;
using EShop.Api.Enum;
using EShop.Api.Generics;
using EShop.Api.Models.Items;
using EShop.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EShop.Api.Services;

public class ItemService(
    AppDbContext context,
    ItemFilterRegistry<Item> filterRegistry) : IItemService
{
    public async Task<ItemResponse> CreateAsync(
        CreateItemRequest request,
        string? ownerId)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("Pavadinimas privalomas");
        }

        Item item = request.Category switch
        {
            ItemCategory.Clothing => new Clothing
            {
                Size = request.Size,
                Color = request.Color,
                Manufacturer = request.Manufacturer
            },
            ItemCategory.Electronics => new Electronics
            {
                Manufacturer = request.Manufacturer,
                Model = request.Model,
                Color = request.Color
            },
            ItemCategory.Furniture => new Furniture
            {
                Material = request.Material,
                Dimensions = request.Dimensions,
                Color = request.Color
            },
            ItemCategory.Transport => new Transport
            {
                Manufacturer = request.Manufacturer,
                Model = request.Model,
                Year = request.Year
            },
            ItemCategory.Footwear => new Footwear
            {
                ShoeSize = request.ShoeSize,
                Color = request.Color,
                Manufacturer = request.Manufacturer
            },
            ItemCategory.Instrument => new Instrument
            {
                InstrumentType = request.InstrumentType,
                Manufacturer = request.Manufacturer,
                Year = request.Year
            },
            _ => throw new ArgumentException("Netinkama kategorija")
        };

        item.Name = request.Name.Trim();
        item.Description = request.Description;
        item.Condition = request.Condition;
        item.OwnerId = ownerId;

        context.Items.Add(item);
        await context.SaveChangesAsync();

        return ItemMapper.ToResponse(item);
    }

    public async Task<List<ItemResponse>> GetAllAsync(
        ItemFilterQuery query)
    {
        var itemsQuery = context.Items
            .AsNoTracking()
            .Where(item => !context.Shipments.Any(s =>
                s.ItemId == item.Id &&
                (s.Status == ShipmentStatus.Shipped ||
                 s.Status == ShipmentStatus.Delivered)));

        itemsQuery = filterRegistry.ApplyAll(itemsQuery, query);

        var items = await itemsQuery
            .OrderByDescending(i => i.Id)
            .ToListAsync();

        return items.Select(ItemMapper.ToResponse).ToList();
    }

    public async Task<List<ItemResponse>> GetByOwnerAsync(string ownerId)
    {
        var items = await context.Items
            .AsNoTracking()
            .Where(i => i.OwnerId == ownerId &&
                !context.Shipments.Any(s =>
                    s.ItemId == i.Id &&
                    (s.Status == ShipmentStatus.Shipped ||
                     s.Status == ShipmentStatus.Delivered)))
            .OrderByDescending(i => i.Id)
            .ToListAsync();

        return items.Select(ItemMapper.ToResponse).ToList();
    }

    public async Task<ItemResponse?> GetByIdAsync(int id)
    {
        var item = await context.Items
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == id);

        return item is null ? null : ItemMapper.ToResponse(item);
    }

    public async Task<ItemResponse?> UpdateAsync(
        int id,
        UpdateItemRequest request,
        string userId)
    {
        var item = await context.Items.FirstOrDefaultAsync(i => i.Id == id);
        if (item is null)
        {
            return null;
        }

        if (item.OwnerId != userId)
        {
            throw new UnauthorizedAccessException(
                "Neturite teisės redaguoti šio skelbimo");
        }

        if (request.Name is not null)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                throw new ArgumentException("Pavadinimas negali būti tuščias");
            }

            item.Name = request.Name.Trim();
        }

        if (request.Description is not null)
        {
            item.Description = request.Description;
        }

        if (request.Condition.HasValue)
        {
            item.Condition = request.Condition.Value;
        }

        switch (item)
        {
            case Clothing clothing:
                if (request.Size.HasValue) clothing.Size = request.Size;
                if (request.Color is not null) clothing.Color = request.Color;
                if (request.Manufacturer is not null) clothing.Manufacturer = request.Manufacturer;
                break;

            case Electronics electronics:
                if (request.Manufacturer is not null) electronics.Manufacturer = request.Manufacturer;
                if (request.Model is not null) electronics.Model = request.Model;
                if (request.Color is not null) electronics.Color = request.Color;
                break;

            case Furniture furniture:
                if (request.Material is not null) furniture.Material = request.Material;
                if (request.Dimensions is not null) furniture.Dimensions = request.Dimensions;
                if (request.Color is not null) furniture.Color = request.Color;
                break;

            case Transport transport:
                if (request.Manufacturer is not null) transport.Manufacturer = request.Manufacturer;
                if (request.Model is not null) transport.Model = request.Model;
                if (request.Year.HasValue) transport.Year = request.Year;
                break;

            case Footwear footwear:
                if (request.ShoeSize.HasValue) footwear.ShoeSize = request.ShoeSize;
                if (request.Color is not null) footwear.Color = request.Color;
                if (request.Manufacturer is not null) footwear.Manufacturer = request.Manufacturer;
                break;

            case Instrument instrument:
                if (request.InstrumentType is not null) instrument.InstrumentType = request.InstrumentType;
                if (request.Manufacturer is not null) instrument.Manufacturer = request.Manufacturer;
                if (request.Year.HasValue) instrument.Year = request.Year;
                break;
        }

        await context.SaveChangesAsync();
        return ItemMapper.ToResponse(item);
    }

    public async Task<bool> DeleteAsync(int id, string userId)
    {
        var item = await context.Items.FirstOrDefaultAsync(i => i.Id == id);
        if (item is null)
        {
            return false;
        }

        if (item.OwnerId != userId)
        {
            throw new UnauthorizedAccessException(
                "Neturite teisės ištrinti šio skelbimo");
        }

        context.Items.Remove(item);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsModeratorAsync(int id)
    {
        var item = await context.Items.FirstOrDefaultAsync(i => i.Id == id);
        if (item is null)
        {
            return false;
        }

        context.Items.Remove(item);
        await context.SaveChangesAsync();
        return true;
    }
}