using QuotesApi.Models;
using QuotesApi.Repositories;

namespace QuotesApi.Extensions;

public static class CollectionEndpointExtensions
{
    public static WebApplication MapCollectionEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/collections");

        group.MapGet("/{id:int}", async (
            int id,
            ICollectionRepository collections,
            CancellationToken ct) =>
        {
            var collection = await collections.GetByIdAsync(id, ct);
            if (collection is null)
                return Results.NotFound();

            return Results.Ok(ToResponse(collection));
        });

        group.MapPost("/", async (
            CreateCollectionRequest request,
            ICollectionRepository collections,
            CancellationToken ct) =>
        {
            var collection = new Collection(request.Name ?? string.Empty, request.OwnerId);
            await collections.AddAsync(collection, ct);

            return Results.Created($"/api/collections/{collection.Id}", ToResponse(collection));
        });

        group.MapPost("/{id:int}/items", async (
            int id,
            AddCollectionItemRequest request,
            ICollectionRepository collections,
            IQuoteRepository quotes,
            CancellationToken ct) =>
        {
            var collection = await collections.GetByIdAsync(id, ct);
            if (collection is null)
                return Results.NotFound();

            var quote = await quotes.GetByIdAsync(request.QuoteId, ct);
            if (quote is null)
                return Results.NotFound();

            collection.AddItem(request.QuoteId);
            await collections.UpdateAsync(collection, ct);

            return Results.Ok(ToResponse(collection));
        });

        group.MapDelete("/{id:int}/items/{quoteId:int}", async (
            int id,
            int quoteId,
            ICollectionRepository collections,
            CancellationToken ct) =>
        {
            var collection = await collections.GetByIdAsync(id, ct);
            if (collection is null)
                return Results.NotFound();

            if (!collection.RemoveItem(quoteId))
                return Results.NotFound();

            await collections.UpdateAsync(collection, ct);
            return Results.NoContent();
        });

        return app;
    }

    private static CollectionResponse ToResponse(Collection collection)
    {
        var items = collection.Items
            .Select(item => new CollectionItemResponse(item.QuoteId, item.AddedAt))
            .ToArray();

        return new CollectionResponse(collection.Id, collection.Name, collection.OwnerId, items);
    }
}
