using System.ComponentModel.DataAnnotations;

namespace RomeroPerezLucas_RefugiAPI.DTOs;

public class AnimalDTO
{
    [MaxLength(50), Required]
    public string Nom { get; set; }
    [Required]
    public string Especie { get; set; }
    public bool EsFemella { get; set; }
    public DateTime DataNaixement { get; set; }
    public double Pes { get; set; }
    [StringLength(15, MinimumLength = 15), Required]
    public string CodiXip { get; set; }

    public AnimalDTO(string nom, string especie, bool esFemella, DateTime dataNaixement, double pes, string codiXip)
    {
        Nom = nom;
        Especie = especie;
        EsFemella = esFemella;
        DataNaixement = dataNaixement;
        Pes = pes;
        CodiXip = codiXip;
    }

    public AnimalDTO() { }
}