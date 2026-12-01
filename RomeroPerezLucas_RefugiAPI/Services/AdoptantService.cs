using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RomeroPerezLucas_RefugiAPI.Data;
using RomeroPerezLucas_RefugiAPI.Models;

namespace RomeroPerezLucas_RefugiAPI.Services;

public class AdoptantService
{
    private RefugiContext _context;
        
    public AdoptantService(RefugiContext context)
    {
        _context = context;
    }
    
    public List<Adoptant> GetTots()
    {
        return _context.Adoptant.ToList();
    }

    public async Task<IActionResult> Adoptar(string dni, string codiXip)
    {
        var animal = await _context.Animal.FirstOrDefaultAsync(a => a.Xip.Codi == codiXip);
        var adoptant = await _context.Adoptant.FirstOrDefaultAsync(a => a.DNI == dni);

        if (animal == null)
        {
            Console.WriteLine();
            return new NotFoundObjectResult($"[Adopció] animal amb xip de codi: '{codiXip}' no trobat");
        }
        
        if (adoptant == null)
        {
            return new NotFoundObjectResult($"[Adopció] adoptant amb DNI: '{dni}' no trobat");
        }

        if (adoptant.Animals.Count >= 3)
        {
            return new ConflictObjectResult($"[Adopció] adoptant {adoptant.Nom} ha arribat al límit d'animals");
        }

        if (animal.EstaAdoptat)
        {
            return new ConflictObjectResult($"[Adopció] {animal.Nom} ja ha estat adoptat");
        }
        
        if (animal.Especie == Especie.GOS && !adoptant.TeJardi)
        {
            return new BadRequestObjectResult($"[Adopció] {animal.Nom} és un gos i {adoptant.Nom} no en té jardi");
        }

        animal.Adoptant = adoptant;
        animal.EstaAdoptat = true;
        animal.DataAdopcio = DateTime.Now;

        foreach (var voluntari in animal.Voluntaris)
        {
            voluntari.Animals.Remove(animal);
        }
        
        _context.SaveChanges();
        
        return new OkObjectResult($"[Adopció] {adoptant.Nom} ha adoptat a {animal.Nom}");
    }

    public bool Retornar(string codiXip)
    {
        var animal = _context.Animal.FirstOrDefault(a => a.Xip.Codi == codiXip);

        if (animal == null)
        {
            Console.WriteLine($"[Retornar] animal amb xip de codi: '{codiXip}' no trobat");
            return false;
        }

        if (!animal.EstaAdoptat)
        {
            Console.WriteLine($"[Retornar] {animal.Nom} no està adoptat");
            return false;
        }
        
        animal.Adoptant = null;
        animal.EstaAdoptat = false;
        animal.DataEntrada = DateTime.Now;
        animal.DataAdopcio = null;
        _context.SaveChanges();
        Console.WriteLine($"[Retornar] s'ha retornat a {animal.Nom}");
        return true;
    }

    public void LlistatAdoptants(int minAnimals)
    {
        foreach (var adoptant in _context.Adoptant
                     .Where(a => a.Animals.Count >= minAnimals)
                     .OrderByDescending(a => a.Animals.Count))
        {
            Console.WriteLine(adoptant+" - Animals: "+adoptant.Animals.Count);
        }
    }

    public async Task<IActionResult> LlistarAnimals(string dni)
    {
        var adoptant = await _context.Adoptant.FirstOrDefaultAsync(a => a.DNI == dni);

        if (adoptant == null)
        {
            return new NotFoundObjectResult($"Adoptant no trobat");
        }
        
        return new OkObjectResult(adoptant.Animals.ToList());
    }
}