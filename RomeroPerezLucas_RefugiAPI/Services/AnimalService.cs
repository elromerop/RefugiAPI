using System.Xml;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RomeroPerezLucas_RefugiAPI.Data;
using RomeroPerezLucas_RefugiAPI.DTOs;
using RomeroPerezLucas_RefugiAPI.Models;

namespace RomeroPerezLucas_RefugiAPI.Services;

public class AnimalService
{
    private RefugiContext _context;
        
    public AnimalService(RefugiContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> GetTots()
    {
        var result = await _context.Animal.ToListAsync();
        return new OkObjectResult(result);
    }
    
    public async Task<IActionResult> CercaPerID(int id)
    {
        var animal = await _context.Animal.FirstOrDefaultAsync(a => a.AnimalID == id);
        if (animal == null)  
            return new NotFoundObjectResult($"No existeix el animal amb id: '{id}'");
        
        return new OkObjectResult(animal);
    }

    public async Task<IActionResult> CrearAnimal(AnimalDTO dto)
    {
        if (await _context.Animal.AnyAsync(a => a.Xip.Codi == dto.CodiXip))
        {
            return new ConflictObjectResult($"Ja hi ha un animal amb xip '{dto.CodiXip}'");
        }

        Especie especie;
        
        try
        {
            especie = Enum.Parse<Especie>(dto.Especie);
        }
        catch
        {
            return new BadRequestObjectResult($"No existeix la especie '{dto.Especie}'");
        }

        var animal = new Animal(dto.Nom, especie , dto.EsFemella, dto.DataNaixement, dto.Pes);

        var xip = new Xip(dto.CodiXip);

        animal.Xip = xip;
        _context.Animal.Add(animal);
        await _context.SaveChangesAsync();
        
        return new ObjectResult(animal) { StatusCode = 201 };
    }

    public List<Animal> GetDisponibles(Especie especie)
    {
        return _context.Animal
            .Where(a => a.Especie == especie && !a.EstaAdoptat)
            .OrderBy(a => a.DataEntrada)
            .ToList();
    }
    
    public async Task<IActionResult> GetDisponibles(string especie)
    {
        Especie newEspecie;
        
        try
        {
            newEspecie = Enum.Parse<Especie>(especie);
        }
        catch
        {
            return new BadRequestObjectResult($"No existeix la especie '{especie}'");
        }
        
        var result = await _context.Animal
            .Where(a => a.Especie == newEspecie && !a.EstaAdoptat)
            .OrderBy(a => a.DataEntrada)
            .ToListAsync();

        return new OkObjectResult(result);
    }

    public Animal? CercaPerXip(string codiXip)
    {
        if (codiXip.Length != 15 || !codiXip.All(char.IsDigit))
        {
            Console.WriteLine($"[NO VÀLID] {codiXip} no vàlid");
            return null;
        }
        
        var animal = _context.Animal.FirstOrDefault(a => a.Xip.Codi == codiXip);

        if (animal == null)
        {
            Console.WriteLine($"[NO TROBAT] {codiXip} no trobat");
            return null;
        }
        
        return animal;
    }

    public async Task<IActionResult> CercaPerCodi(string codiXip)
    {
        var animal = await _context.Animal.FirstOrDefaultAsync(a => a.Xip.Codi == codiXip);

        if (animal == null)
        {
            return new NotFoundObjectResult($"[NO TROBAT] {codiXip} no trobat");
        }
        
        return new OkObjectResult(animal);
    }

    public List<Animal> CercaPerNom(string text)
    {
        text = text.ToLower();
        
        return _context.Animal
            .Where(a => a.Nom.ToLower().Contains(text))
            .ToList();
    }

    public bool CanviarMare(string codiXipCria, string? codiXipMare)
    {
        var cria = _context.Animal.FirstOrDefault(a => a.Xip.Codi == codiXipCria);
        
        if (cria == null)
        {
            Console.WriteLine($"[NO TROBAT] cria amb xip '{codiXipCria}' no trobada");
            return false;
        }

        if (codiXipMare != null)
        {
            var mare = _context.Animal.FirstOrDefault(a => a.Xip.Codi == codiXipMare);

            if (mare == null)
            {
                Console.WriteLine($"[NO TROBAT] mare amb xip '{codiXipMare}' no trobada");
                return false;
            }

            if (!mare.EsFemella)
            {
                Console.WriteLine($"[NO VÀLID] {mare.Nom} no es una famella");
                return false;
            }

            if (mare == cria.Mare)
            {
                Console.WriteLine($"[NO VÀLID] {mare.Nom} ja és la mare de {cria.Nom}");
                return false;
            }

            cria.Mare = mare;
            
            Console.WriteLine($"[MARE CANVIADA] {mare.Nom} és la nova mare de {cria.Nom}");
            _context.SaveChanges();
            return true;
        }

        if (cria.Mare == null)
        {
            Console.WriteLine($"[NO VÀLID] {cria.Nom} ja no té mare");
            return false;
        }
        
        cria.Mare = null;
        
        Console.WriteLine($"[MARE CANVIADA] {cria.Nom} es queda sense mare");
        _context.SaveChanges();
        return true;
    }

    public bool RegistrarCria(string codiXipMare, Animal cria)
    {
        if (_context.Animal.FirstOrDefault(a => a.Xip.Codi == cria.Xip.Codi) != null)
        {
            Console.WriteLine($"[NO VÀLID] ja existeix una cria amb el xip '{cria.Xip.Codi}'");
            return false;
        }
        
        _context.Add(cria);
        _context.SaveChanges();
        
        var mare = _context.Animal.FirstOrDefault(a => a.Xip.Codi == codiXipMare);

        if (mare == null)
        {
            Console.WriteLine($"[NO TROBAT] mare amb xip '{codiXipMare}' no trobada");
            return false;
        }
        
        if (!mare.EsFemella)
        {
            Console.WriteLine($"[NO VÀLID] la mare '{mare.Nom}' no és una famella");
            return false;
        }
        
        if (cria.Especie != mare.Especie)
        {
            Console.WriteLine($"[NO VÀLID] la cria '{cria.Nom}' no és de la mateixa espècie que la mare '{mare.Nom}'");
            return false;
        }
        
        if (mare.DataNaixement > cria.DataNaixement)
        {
            Console.WriteLine($"[NO VÀLID] la cria '{cria.Nom}' no pot haver nèixer abans que la mare '{mare.Nom}'");
            return false;
        }

        cria.Mare = mare;
        Console.WriteLine($"[CRIA REGISTRADA] la cria '{cria.Nom}' ha estat registrada amb la mare '{mare.Nom}'");
        _context.SaveChanges();
        return true;
    }

    public List<Animal> Descendents(string codiXip)
    {
        var animal = _context.Animal.FirstOrDefault(a => a.Xip.Codi == codiXip);

        if (animal == null)
        {
            Console.WriteLine($"[NO TROBAT] xip '{codiXip}' no trobat");
            return new List<Animal>();
        }

        return Descendents(animal);
    }

    private List<Animal> Descendents(Animal animal)
    {
        HashSet<Animal> descendents = new();

        foreach (var cria in animal.Cries)
        {
            if (descendents.Contains(cria)) continue;
            
            descendents.Add(cria);
            var descendentsCria = Descendents(cria);
            if (descendentsCria != null && descendentsCria.Count > 0)
            {
                foreach (var a in descendentsCria) descendents.Add(a);
            }
        }

        return descendents.ToList();
    }

    public void CalcularDespesaMes()
    {
        float despesaTotal = 0f;
        Animal animalMesCar = null;
        float despesaMajor = 0f;
        
        foreach (var animal in _context.Animal)
        {
            var previa = animal.DespesaAcumulada;

            float despesaMes = 0f;

            switch (animal.Especie)
            {
                case Especie.GOS: despesaMes = 60f; break;
                case Especie.GAT: despesaMes = 40f; break;
                case Especie.CONILL: despesaMes = 15f; break;
                case Especie.AU: despesaMes = 10f; break;
                case Especie.ALTRES: despesaMes = 20f; break;
            }

            if (animal.Voluntaris.Count > 0) despesaMes *= 0.90f;

            if (DateTime.Today.Year - animal.DataNaixement.Year >= 8) despesaMes *= 1.3f;

            float count = 0;
            foreach (var cria in animal.Cries)
                if (!cria.EstaAdoptat)
                    count++;

            if (count > 0) despesaMes *= (1f+(count / 10));

            animal.DespesaAcumulada += (decimal)despesaMes;

            despesaTotal += despesaMes;

            if (despesaMes > despesaMajor)
            {
                despesaMajor = despesaMes;
                animalMesCar = animal;
            }
            
            Console.WriteLine("[DESPESA MES] " +
                              "Animal: '"+animal.Nom+"', " +
                              "prèvia: '"+previa+"$', " +
                              "del mes: '"+despesaMes+"$', " +
                              "actual: '"+animal.DespesaAcumulada+"$'");
        }

        _context.SaveChanges();
        
        Console.WriteLine("[DESPESA MES REFUGI] " +
                          "Total: '"+despesaTotal+"$', " +
                          "Animal més car: '"+animalMesCar.Nom+"', " +
                          "Preu animal més car: '"+despesaMajor+"$'");
    }
    
    public void EstadistiquesPerEspecie()
    {
        var stats = _context.Animal
            .GroupBy(a => a.Especie)
            .Select(g => new
            {
                Especie = g.Key,
                Total = g.Count(),
                Adoptats = g.Count(ag => ag.EstaAdoptat),
                Disponibles = g.Count(ag => !ag.EstaAdoptat),
                PesMitja = g.Average(ag => ag.Pes).ToString("N1")
            })
            .OrderByDescending(o => o.Total);

        foreach (var s in stats)
        {
            Console.WriteLine($"[{s.Especie}] " +
                              $"Total: '{s.Total}', " +
                              $"Adoptats: '{s.Adoptats}', " +
                              $"Disponibles: '{s.Disponibles}', " +
                              $"Pes Mitjà: '{s.PesMitja}'");
        }
    }

    public async Task<IActionResult> EsborrarAnimal(int id)
    {
        var animal = await _context.Animal.FindAsync(id);
        if (animal == null)
        {
            return new NotFoundObjectResult($"No existeix cap animal amb l'id '{id}'");
        }

        bool teCries = await _context.Animal.FirstOrDefaultAsync(a => a.Mare != null && a.Mare.AnimalID == id) != null;
        
        
        if (teCries)
        {
            return new ConflictObjectResult("El animal té cries");
        }
        
        if (animal.EstaAdoptat)
        {
            return new ConflictObjectResult($"El animal està adoptat");
        }
        
        _context.Xip.Remove(animal.Xip);
        _context.Animal.Remove(animal);
        await _context.SaveChangesAsync();
        return new NoContentResult();   
    }

    public async Task<IActionResult> Modificar(int id, string? nom, double? pes)
    {
        var animal = await _context.Animal.FirstOrDefaultAsync(a => a.AnimalID == id);

        if (animal == null)
        {
            return new NotFoundObjectResult($"No existeix cap animal amb l'id '{id}'");
        }

        if (pes == null && nom == null)
        {
            return new BadRequestObjectResult($"Cap paràmetre donat");
        }

        if (pes != null && ((double)pes > 100f || (double)pes < 0.1f))
        {
            return new BadRequestObjectResult($"Pes fora de rang");
        }
        
        if (pes != null) animal.Pes = (double)pes;
        if (nom != null) animal.Nom = (string)nom;
        
        _context.SaveChanges();
        
        return new OkObjectResult(animal);
    }
}