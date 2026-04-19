using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class ResourceService : IResourceService
{
    private readonly IResourceRepository _repository;
    private const decimal PremiumSurcharge = 100.0m;
    private const int StandardMonthlyHours = 730;

    public ResourceService(IResourceRepository repository)
    {
        _repository = repository;
    }

    public async Task<ResourceResponseDto> CreateVirtualMachineAsync(VirtualMachineRequestDto dto)
    {
        var resource = new VirtualMachine
        {
            Id = Guid.NewGuid(),
            ResourceName = dto.ResourceName,
            Region = dto.Region,
            BaseHourlyRate = dto.BaseHourlyRate,
            CpuCores = dto.CpuCores,
            RamMemoryGb = dto.RamMemoryGb
        };

        ApplyPremiumLogic(resource, dto.Premium);
        await _repository.AddAsync(resource);

        return MapToResponse(resource, StandardMonthlyHours);
    }

    public async Task<ResourceResponseDto> CreateManagedDatabaseAsync(DatabaseRequestDto dto)
    {
        var resource = new ManagedDatabase
        {
            Id = Guid.NewGuid(),
            ResourceName = dto.ResourceName,
            Region = dto.Region,
            BaseHourlyRate = dto.BaseHourlyRate,
            DatabaseEngine = dto.DatabaseEngine,
            StorageCapacityGb = dto.StorageCapacityGb
        };

        ApplyPremiumLogic(resource, dto.Premium);
        await _repository.AddAsync(resource);

        return MapToResponse(resource, StandardMonthlyHours);
    }

    public async Task<IEnumerable<ResourceResponseDto>> GetAllResourcesAsync()
    {
        var resources = await _repository.GetAllAsync();
        var responses = new List<ResourceResponseDto>();

        foreach (var resource in resources)
        {
            var response = MapToResponse(resource, StandardMonthlyHours);
            responses.Add(response);
        }

        return responses;
    }

    private void ApplyPremiumLogic(CloudResource resource, bool premiumFromDto)
    {
        //  Si Premium=true en DTO O si nombre contiene "Premium" → recargo Q100
        resource.Premium = premiumFromDto || resource.ResourceName.Contains("Premium", StringComparison.OrdinalIgnoreCase);
        if (resource.Premium) 
            resource.BaseHourlyRate += PremiumSurcharge / StandardMonthlyHours;
    }

    private ResourceResponseDto MapToResponse(CloudResource resource, int activeHours)
    {
        decimal subtotal = 0;

        if (resource is IMonthlyBillable billable)
        {
            subtotal = billable.CalculateEstimatedMonthlyCost(activeHours);
        }

        decimal discount = GetRegionDiscount(resource.Region);
        decimal total = subtotal * (1 - discount);

        return new ResourceResponseDto
        {
            Id = resource.Id,
            ResourceName = resource.ResourceName,
            Region = resource.Region,
            ResourceType = resource.GetType().Name,
            MonthlyCost = Math.Round(total, 2),
            Premium = resource.Premium
        };
    }

    private decimal GetRegionDiscount(string region)
    {
        return region.ToLower() switch
        {
            "us-east-1" => 0.05m,
            _ => 0m
        };
    }
}