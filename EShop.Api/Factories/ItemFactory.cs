using EShop.Api.Models;
using EShop.Api.Models.Items;
using EShop.Api.DTO;

namespace EShop.Api.Factories;

public static class ItemFactory
{
    public static Item Create(CreateItemRequest request)
    {
        return request.Category.Trim().ToLowerInvariant() switch
        {
            "clothing" => new Clothing
            {
                Name = request.Name,
                Condition = request.Condition,
                Description = request.Description,
                Size = request.Size,
                Color = request.Color,
                Manufacturer = request.Manufacturer
            },

            "electronics" => new Electronics
            {
                Name = request.Name,
                Condition = request.Condition,
                Description = request.Description,
                Model = request.Model,
                Color = request.Color,
                Manufacturer = request.Manufacturer
            },

            "furniture" => new Furniture
            {
                Name = request.Name,
                Condition = request.Condition,
                Description = request.Description,
                Material = request.Material,
                Color = request.Color,
                Dimensions = request.Dimensions
            },

            "transport" => new Transport
            {
                Name = request.Name,
                Condition = request.Condition,
                Description = request.Description,
                Manufacturer = request.Manufacturer,
                Model = request.Model,
                Year = request.Year
            },

            "footwear" => new Footwear
            {
                Name = request.Name,
                Condition = request.Condition,
                Description = request.Description,
                ShoeSize = request.ShoeSize,
                Color = request.Color,
                Manufacturer = request.Manufacturer
            },

            "instrument" => new Instrument
            {
                Name = request.Name,
                Condition = request.Condition,
                Description = request.Description,
                InstrumentType = request.InstrumentType,
                Manufacturer = request.Manufacturer,
                Year = request.Year
            },

            _ => throw new ArgumentException(
                "Nežinoma prekės kategorija. Galimos kategorijos: " +
                "Clothing, Electronics, Furniture, Transport, Footwear, Instrument.")
        };
    }
    public static void Update(Item item, UpdateItemRequest request)
    {
        if (request.Name is not null)
            item.Name = request.Name;

        if (request.Condition.HasValue)
            item.Condition = request.Condition.Value;

        if (request.Description is not null)
            item.Description = request.Description;

        switch (item)
        {
            case Clothing clothing:
                if (request.Size.HasValue)
                    clothing.Size = request.Size;

                if (request.Color is not null)
                    clothing.Color = request.Color;

                if (request.Manufacturer is not null)
                    clothing.Manufacturer = request.Manufacturer;
                break;

            case Electronics electronics:
                if (request.Model is not null)
                    electronics.Model = request.Model;

                if (request.Color is not null)
                    electronics.Color = request.Color;

                if (request.Manufacturer is not null)
                    electronics.Manufacturer = request.Manufacturer;
                break;

            case Furniture furniture:
                if (request.Material is not null)
                    furniture.Material = request.Material;

                if (request.Color is not null)
                    furniture.Color = request.Color;

                if (request.Dimensions is not null)
                    furniture.Dimensions = request.Dimensions;
                break;

            case Transport transport:
                if (request.Manufacturer is not null)
                    transport.Manufacturer = request.Manufacturer;

                if (request.Model is not null)
                    transport.Model = request.Model;

                if (request.Year.HasValue)
                    transport.Year = request.Year;
                break;

            case Footwear footwear:
                if (request.ShoeSize.HasValue)
                    footwear.ShoeSize = request.ShoeSize;

                if (request.Color is not null)
                    footwear.Color = request.Color;

                if (request.Manufacturer is not null)
                    footwear.Manufacturer = request.Manufacturer;
                break;

            case Instrument instrument:
                if (request.InstrumentType is not null)
                    instrument.InstrumentType = request.InstrumentType;

                if (request.Manufacturer is not null)
                    instrument.Manufacturer = request.Manufacturer;

                if (request.Year.HasValue)
                    instrument.Year = request.Year;
                break;

            default:
                throw new ArgumentException("Nežinomas prekės tipas.");
        }
    }
}