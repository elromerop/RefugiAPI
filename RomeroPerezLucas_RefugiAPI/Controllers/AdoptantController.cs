using Microsoft.AspNetCore.Mvc;

namespace RomeroPerezLucas_RefugiAPI.Services;

public class AdoptantController
{
    private AdoptantService _service;
    
    public AdoptantController(AdoptantService service)
    {
        _service = service;
    }
    
    [HttpPut("/api/adoptants/{dni}/adopta/{codiXip}")]
    public async Task<IActionResult> Adoptar(string dni, string codiXip)
    {
        return await _service.Adoptar(dni, codiXip);
    }
    
    [HttpGet("/api/adoptants/{dni}/animals")]
    public async Task<IActionResult> Disponibles(string dni)
    {
        return await _service.LlistarAnimals(dni);
    }
}