namespace De.Amaic.Shared.Dtos
{
    public class ListDto<T>
    {
        public string Object { get; set; } = string.Empty;
        public T[] Data { get; set; } = [];
    }
}