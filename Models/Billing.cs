namespace HospitalRecordSystem.Models
{
    // ABSTRACTION + POLYMORPHISM
    public abstract class Billing
    {
        public decimal ConsultationFee { get; set; }
        public decimal MedicineCharges { get; set; }
        public decimal TaxPercent { get; set; }
        // AGGREGATION: a bill refers to the appointment it was made for
public Appointment? Appointment { get; set; }

        public abstract string PaymentMethod { get; }

        public decimal SubTotal => ConsultationFee + MedicineCharges;
        public decimal TaxAmount => Math.Round(SubTotal * TaxPercent / 100m, 2);

        // each payment type calculates the final amount differently
        public abstract decimal CalculateFinalAmount();
    }

    public class CashBilling : Billing
    {
        public override string PaymentMethod => "Cash";
        public override decimal CalculateFinalAmount() => SubTotal + TaxAmount;
    }

    public class InsuranceBilling : Billing
    {
        public const decimal InsuranceCoverage = 0.80m; // insurance pays 80%
        public override string PaymentMethod => "Insurance";
        public override decimal CalculateFinalAmount()
            => Math.Round((SubTotal + TaxAmount) * (1 - InsuranceCoverage), 2); // patient pays 20%
    }
}