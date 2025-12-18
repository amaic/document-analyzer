namespace De.Amaic.Shared.Types
{
    public record Model(
        string Id,
        string Object,
        DateTimeOffset Created,
        string OwnedBy
    );
}