using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResourcesController : ControllerBase
{
    private readonly IResourceService _resourceService;

    public ResourcesController(IResourceService resourceService)
    {
        _resourceService = resourceService;
    }

    [HttpPost("virtual-machines")]
    public async Task<ActionResult<ResourceResponseDto>> CreateVirtualMachine(
        [FromBody] VirtualMachineRequestDto dto)
    {
        var result = await _resourceService.CreateVirtualMachineAsync(dto);
        return CreatedAtAction(nameof(GetAllResources), new { id = result.Id }, result);
    }

    [HttpPost("managed-databases")]
    public async Task<ActionResult<ResourceResponseDto>> CreateManagedDatabase(
        [FromBody] DatabaseRequestDto dto)
    {
        var result = await _resourceService.CreateManagedDatabaseAsync(dto);
        return CreatedAtAction(nameof(GetAllResources), new { id = result.Id }, result);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ResourceResponseDto>>> GetAllResources()
    {
        var resources = await _resourceService.GetAllResourcesAsync();
        return Ok(resources);
    }
}