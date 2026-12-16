using SimpleAuctions.DTOs;
using SimpleAuctions.Repositories;
using SimpleAuctions.Rules;

namespace SimpleAuctions.Endpoints;

// Uppdaterad för att hantera de nya auktionsfälten
// och använda valideringsreglerna från AuctionRules.
public static class AuctionEndpoints
{
    public static void MapAuctionEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/auctions");

        // Hämtar alla auktioner.
        group.MapGet("", async (AuctionRepository repository) =>
            Results.Ok(await repository.GetAll()));

        // Hämtar en auktion med dess uppgifter och budhistorik.
        group.MapGet("/{id:int}", async (int id, AuctionRepository auctions, BidRepository bids) =>
        {
            var auction = await auctions.GetById(id);

            if (auction is null)
                return Results.NotFound();

            var history = await bids.GetByAuction(id);
            bool ended = DateTimeOffset.UtcNow >= auction.EndTime;
            var highest = history.FirstOrDefault();

            return Results.Ok(new
            {
                auction.Id,
                auction.Name,
                auction.Description,
                auction.Category,
                auction.StartingPrice,
                auction.StartTime,
                auction.EndTime,
                auction.SellerId,
                ended,
                currentPrice = highest?.Amount,
                winnerId = ended ? highest?.BuyerId : null,
                bids = history
            });
        });

        // Skapar en ny auktion.
        group.MapPost("", async (CreateAuctionDto data, HttpContext context, AuctionRepository repository) =>
        {
            // Kontrollerar att användaren är inloggad.
            int? sellerId = context.Session.GetInt32("UserId");

            if (sellerId is null)
                return Results.Unauthorized();

            // Kontrollerar auktionsuppgifterna innan de sparas.
            var error = AuctionRules.Validate(
                data.Name,
                data.Description,
                data.Category,
                data.StartingPrice,
                data.StartTime,
                data.EndTime);

            // Returnerar 400 om någon uppgift är ogiltig.
            if (error is not null)
                return Results.BadRequest(new { message = error });

            // Sparar auktionen om alla uppgifter är giltiga.
            var auction = await repository.Create(
                data.Name.Trim(),
                data.Description.Trim(),
                data.Category,
                data.StartingPrice,
                data.StartTime,
                data.EndTime,
                sellerId.Value);

            return Results.Created($"/api/auctions/{auction.Id}", auction);
        });
    }
}
