using Domain.Entities;
// using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Application.Interfaces;

namespace Infrastructure.Repositories;

public class ResourceRepository : IResourceRepository
{
    private readonly AppDbContext _context;

    public ResourceRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CloudResource>> GetAllAsync()
    {
        return await _context.CloudResources.ToListAsync();
    }

    public async Task<CloudResource?> GetByIdAsync(Guid id)
    {
        return await _context.CloudResources.FindAsync(id);
    }

    public async Task AddAsync(CloudResource resource)
    {
        await _context.CloudResources.AddAsync(resource);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(CloudResource resource)
    {
        _context.CloudResources.Update(resource);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var resource = await _context.CloudResources.FindAsync(id);
        if (resource != null)
        {
            _context.CloudResources.Remove(resource);
            await _context.SaveChangesAsync();
        }
    }
}