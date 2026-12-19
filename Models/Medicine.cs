namespace HospitalRecordSystem.Models
{
    public class Medicine
    {
        private decimal _price;
        private int _stock;

        public int MedicineID { get; set; }
        public string MedicineName { get; set; } = "";

        // ENCAPSULATION: price and stock cannot be negative
        public decimal UnitPrice
        {
            get => _price;
            set
            {
                if (value < 0) throw new ArgumentException("Price cannot be negative.");
                _price = value;
            }
        }

        public int StockQuantity
        {
            get => _stock;
            set
            {
                if (value < 0) throw new ArgumentException("Stock cannot be negative.");
                _stock = value;
            }
        }

        public bool IsLowStock => StockQuantity < 10;
    }
}