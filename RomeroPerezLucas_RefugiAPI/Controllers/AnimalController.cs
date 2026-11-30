using Microsoft.AspNetCore.Mvc;

namespace RomeroPerezLucas_RefugiAPI.Services;

public class AnimalController
{
    private AnimalService _service;
    
    public AnimalController(AnimalService service)
    {
        _service = service;
    }
    
    [HttpGet("/api/animals")]
    public async Task<IActionResult> GetTots()
    {
        return await _service.GetTots();
    }
    
    [HttpGet("/api/animals/{id}")]
    public async Task<IActionResult> CercaPerID(int id)
    {
        return await _service.CercaPerID(id);
    }
}