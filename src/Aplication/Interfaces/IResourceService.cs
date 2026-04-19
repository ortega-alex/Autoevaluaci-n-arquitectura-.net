using Application.DTOs;

namespace Application.Interfaces;

public interface IResourceService
{
    Task<ResourceResponseDto> CreateVirtualMachineAsync(VirtualMachineRequestDto dto);
    Task<ResourceResponseDto> CreateManagedDatabaseAsync(DatabaseRequestDto dto);
    Task<IEnumerable<ResourceResponseDto>> GetAllResourcesAsync();
}