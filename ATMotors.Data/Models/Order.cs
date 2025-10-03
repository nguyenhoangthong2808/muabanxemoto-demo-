namespace ATMotors.Data.Models
{
    public class Order
    {
        public string? FirebaseKey { get; set; }

        public string Id { get; set; } = Guid.NewGuid().ToString();
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;

        public string Username { get; set; } = "";
        public List<OrderItem> Items { get; set; } = new();
        public decimal TotalPrice { get; set; }
        public bool IsConfirmed { get; set; } = false;
        public bool IsDelivered { get; set; } = false;
       
        public string? FirebaseId
        {
            get => FirebaseKey;
            set => FirebaseKey = value;
        }
    }

    public class OrderItem
    {
        public string CarId { get; set; } = "";
        public string CarName { get; set; } = "";
        public string ImageUrl { get; set; } = "";
        public decimal Price { get; set; }
        public int Quantity { get; set; } = 1;
    }
}
