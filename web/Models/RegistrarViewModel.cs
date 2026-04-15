using Microsoft.AspNetCore.Mvc.Rendering;

namespace web.Models;

public class RegistrarViewModel
{
    public UsuarioRegistro Form { get; set; } = new();
    public List<SelectListItem> Countries { get; set; } = new();
    public List<SelectListItem> UserTypes { get; set; } = new();
    public List<SelectListItem> Occupations { get; set; } = new();
    public List<InterestOption> Interests { get; set; } = new();
}

public record InterestOption(int Id, string Name);
