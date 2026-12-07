using EShop.Api.Enum;

namespace EShop.Api.DTO.Shipments;

public sealed record ShipmentResponse(
    int Id,
    int ItemId,
    string? ItemName,
    string SenderId,
    string ReceiverId,
    DeliveryMethod Method,
    string RecipientName,
    string PhoneNumber,
    string Destination,
    string? TrackingCode,
    ShipmentStatus Status,
    DateTime CreatedAt,
    DateTime? ShippedAt,
    DateTime? DeliveredAt);