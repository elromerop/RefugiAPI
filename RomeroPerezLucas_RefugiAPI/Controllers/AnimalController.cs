using Microsoft.AspNetCore.Mvc;
using RomeroPerezLucas_RefugiAPI.DTOs;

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

    [HttpGet("/api/animals/disponibles/{especie}")]
    public async Task<IActionResult> Disponibles(string especie)
    {
        return await _service.GetDisponibles(especie);
    }
    
    [HttpGet("/api/animals/xip/{codi}")]
    public async Task<IActionResult> CercaPerXip(string codi)
    {
        return await _service.CercaPerCodi(codi);
    }
    
    [HttpPost("/api/animals")]
    public async Task<IActionResult> CrearAnimal(AnimalDTO dto)
    {
        return await _service.CrearAnimal(dto);
    }
    
    [HttpDelete("/api/animals/{id}")]
    public async Task<IActionResult> EsborrarAnimal(int id)
    {
        return await _service.EsborrarAnimal(id);
    }

    [HttpPut("/api/animals/{id}")]
    public async Task<IActionResult> Modificar(int id, [FromQuery] string? nom, [FromQuery] double? pes)
    {
        return await _service.Modificar(id, nom, pes);
    }
}