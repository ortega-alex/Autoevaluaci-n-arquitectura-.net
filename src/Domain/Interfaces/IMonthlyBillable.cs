namespace Domain.Interfaces;

public interface IMonthlyBillable
{
    decimal CalculateEstimatedMonthlyCost(int activeHours);
}
