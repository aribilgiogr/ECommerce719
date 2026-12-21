namespace Core.Concretes.DTOs
{
    // Upsert -> Update or Insert
    public class UpsertCartItemDto
    {
        public string ProductId { get; set; } = null!;
        public int Quantity { get; set; }
        public string CartId { get; set; } = null!;
    }
}
