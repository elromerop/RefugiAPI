using Microsoft.AspNetCore.Mvc;

namespace RomeroPerezLucas_RefugiAPI.Services;

public class AnimalController
{
    private AnimalService _service;
    
    public AnimalController(AnimalService service)
    {
        _service = service;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetTots()
    {
        return await _service.GetTots();
    }
}