namespace Application.DTOs;

public class DatabaseRequestDto
{
    public string ResourceName { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public decimal BaseHourlyRate { get; set; }
    public string DatabaseEngine { get; set; } = string.Empty;
    public int StorageCapacityGb { get; set; }
    public bool Premium { get; set; }
}