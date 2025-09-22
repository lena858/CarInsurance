namespace CarInsurance.Models
{
    public class Insurance
    {
        public int Id { get; set; }
        public string DriverName { get; set; }
        public int Age { get; set; }
        public string CarMake { get; set; }
        public string CarModel { get; set; }
        public int CarYear { get; set; }
        public bool HadDUI { get; set; }
        public int SpeedingTickets { get; set; }
        public decimal Quote { get; set; }
    }
}
