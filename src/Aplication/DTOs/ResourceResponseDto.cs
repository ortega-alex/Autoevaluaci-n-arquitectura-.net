namespace Application.DTOs;

public class ResourceResponseDto
{
    public Guid Id { get; set; }
    public string ResourceName { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string ResourceType { get; set; } = string.Empty;
    public decimal MonthlyCost { get; set; }
    public bool Premium { get; set; }
}