using QuotesApi.Models;
using Xunit;

namespace QuotesApi.Tests;

public sealed class CollectionTests
{
    [Fact]
    public void CreateCollection_SetsNameAndOwnerAndStartsEmpty()
    {
        var collection = new Collection("Favorite quotes", 42);

        Assert.Equal("Favorite quotes", collection.Name);
        Assert.Equal(42, collection.OwnerId);
        Assert.Empty(collection.Items);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  \t")]
    public void CreateCollection_RejectsBlankName(string name)
    {
        Assert.Throws<CollectionDomainException>(() => new Collection(name, 42));
    }

    [Theory]
    [InlineData(2)]
    [InlineData(81)]
    public void CreateCollection_RejectsNamesOutsideLengthRange(int length)
    {
        var name = new string('a', length);

        Assert.Throws<CollectionDomainException>(() => new Collection(name, 42));
    }

    [Theory]
    [InlineData(3)]
    [InlineData(80)]
    public void CreateCollection_AcceptsNameLengthBoundaries(int length)
    {
        var name = new string('a', length);

        Assert.Equal(name, new Collection(name, 42).Name);
    }

    [Fact]
    public void AddItem_StoresQuoteIdAndTimestamp()
    {
        var collection = new Collection("Favorite quotes", 42);

        collection.AddItem(7);

        var item = Assert.Single(collection.Items);
        Assert.Equal(7, item.QuoteId);
        Assert.NotEqual(default(DateTimeOffset), item.AddedAt);
        Assert.Equal(TimeSpan.Zero, item.AddedAt.Offset);
    }

    [Fact]
    public void AddItem_RejectsDuplicateQuoteId()
    {
        var collection = new Collection("Favorite quotes", 42);
        collection.AddItem(7);
        var original = Assert.Single(collection.Items);

        Assert.Throws<CollectionDomainException>(() => collection.AddItem(7));

        Assert.Same(original, Assert.Single(collection.Items));
    }

    [Fact]
    public void AddItem_AcceptsExactlyFiftyItems()
    {
        var collection = CreateFullCollection();

        Assert.Equal(50, collection.Items.Count);
    }

    [Fact]
    public void AddItem_RejectsFiftyFirstItem()
    {
        var collection = CreateFullCollection();

        Assert.Throws<CollectionDomainException>(() => collection.AddItem(51));

        Assert.Equal(50, collection.Items.Count);
        Assert.DoesNotContain(collection.Items, item => item.QuoteId == 51);
    }

    [Fact]
    public void RemoveItem_RemovesOnlyTheRequestedItem()
    {
        var collection = new Collection("Favorite quotes", 42);
        collection.AddItem(7);
        collection.AddItem(8);

        Assert.True(collection.RemoveItem(7));
        Assert.Equal(8, Assert.Single(collection.Items).QuoteId);
    }

    [Fact]
    public void RemoveItem_ReturnsFalseForMissingItem()
    {
        var collection = new Collection("Favorite quotes", 42);
        collection.AddItem(7);

        Assert.False(collection.RemoveItem(8));
        Assert.Equal(7, Assert.Single(collection.Items).QuoteId);
    }

    [Fact]
    public void CollectionItem_ComparesBothValues()
    {
        var timestamp = DateTimeOffset.UnixEpoch;
        var item = new CollectionItem(7, timestamp);
        var equalItem = new CollectionItem(7, timestamp);

        Assert.Equal(item, equalItem);
        Assert.Equal(item.GetHashCode(), equalItem.GetHashCode());
        Assert.NotEqual(item, new CollectionItem(8, timestamp));
        Assert.NotEqual(item, new CollectionItem(7, timestamp.AddSeconds(1)));
    }

    private static Collection CreateFullCollection()
    {
        var collection = new Collection("Favorite quotes", 42);
        for (var quoteId = 1; quoteId <= 50; quoteId++)
            collection.AddItem(quoteId);

        return collection;
    }
}
