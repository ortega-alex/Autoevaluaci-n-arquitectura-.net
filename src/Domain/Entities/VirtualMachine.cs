using Domain.Interfaces;

namespace Domain.Entities;

public class VirtualMachine : CloudResource, IMonthlyBillable
{
    public int CpuCores { get; set; }
    public int RamMemoryGb { get; set; }

    private const decimal CostPerCore = 10.0m;
    private const decimal CostPerGbRam = 2.0m;

    public decimal CalculateEstimatedMonthlyCost(int activeHours)
    {
        decimal baseCost = BaseHourlyRate * activeHours;
        decimal coreCost = CpuCores * CostPerCore * activeHours;
        decimal ramCost = RamMemoryGb * CostPerGbRam * activeHours;
        
        return baseCost + coreCost + ramCost;
    }
}