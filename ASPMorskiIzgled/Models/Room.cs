namespace ASPMorskiIzgled.Models
{
    public class Room
    {
        public int Id { get; set; }

        public int RoomTypeId { get; set; } //FK
        public RoomType RoomTypes { get; set; } //table

        public string Description { get; set; }
        public string Photo { get; set; }
        public decimal Price { get; set; }
        public ICollection<Reservation> Reservations { get; set; }
        public DateTime DateReg { get; set; }
    }
}
