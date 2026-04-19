namespace Application.DTOs;

public class VirtualMachineRequestDto
{
    public string ResourceName { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public decimal BaseHourlyRate { get; set; }
    public int CpuCores { get; set; }
    public int RamMemoryGb { get; set; }
    public bool Premium { get; set; }
}