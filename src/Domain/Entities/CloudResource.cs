using Domain.Interfaces;

namespace Domain.Entities;

public abstract class CloudResource
{
    public Guid Id { get; set; }
    public string ResourceName { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public decimal BaseHourlyRate { get; set; }
    public bool Premium { get; set; }
}