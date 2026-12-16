namespace SimpleAuctions.Models;

// public record Auction(int Id, string Name, DateTimeOffset EndTime, int SellerId);


// Modellen saknade tidigare beskrivning, kategori, startpris och starttid.
// Fälten läggs till för att kunna hantera alla auktionsuppgifter.
public record Auction(
    int Id,
    string Name,
    string Description,
    string Category,
    decimal StartingPrice,
    DateTimeOffset StartTime,
    DateTimeOffset EndTime,
    int SellerId);