namespace DotnetPostgresApp.Models
{
    public enum PaymentType
    {
        Online,
        COD
    }

    public enum Gender
    {
        Male,
        Female,
        Other
    }

    public class Order
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public int Age { get; set; }
        public Gender Gender { get; set; }
        public PaymentType PaymentType { get; set; }
        public string OrderItem { get; set; } = "";
    }
}