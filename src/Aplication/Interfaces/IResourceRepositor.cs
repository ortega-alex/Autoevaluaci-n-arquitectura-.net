using Domain.Entities;

namespace Application.Interfaces;

public interface IResourceRepository
{
    Task<IEnumerable<CloudResource>> GetAllAsync();
    Task<CloudResource?> GetByIdAsync(Guid id);
    Task AddAsync(CloudResource resource);
    Task UpdateAsync(CloudResource resource);
    Task DeleteAsync(Guid id);
}