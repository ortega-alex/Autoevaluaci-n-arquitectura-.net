using Domain.Interfaces;

namespace Domain.Entities;

public class ManagedDatabase : CloudResource, IMonthlyBillable
{
    public string DatabaseEngine { get; set; } = string.Empty;
    public int StorageCapacityGb { get; set; }

    private const decimal CostPerGbStorage = 0.50m;
    private const decimal EngineBaseCost = 50.0m;

    public decimal CalculateEstimatedMonthlyCost(int activeHours)
    {
        decimal baseCost = BaseHourlyRate * activeHours;
        decimal engineCost = EngineBaseCost * activeHours;
        decimal storageCost = StorageCapacityGb * CostPerGbStorage * activeHours;
        
        return baseCost + engineCost + storageCost;
    }
}