namespace SimpleAuctions.DTOs;

// public record CreateAuctionDto(string Name, DateTimeOffset EndTime);

// Tidigare kunde användaren endast skicka namn och sluttid.
// De nya fälten behövs för att skapa en auktion enligt Requirements.md.
public record CreateAuctionDto(
    string Name,
    string Description,
    string Category,
    decimal StartingPrice,
    DateTimeOffset StartTime,
    DateTimeOffset EndTime);