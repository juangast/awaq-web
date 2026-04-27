using Microsoft.AspNetCore.Mvc.Rendering;

namespace web.Models;

public class RegistrarViewModel
{
    public UsuarioRegistro Form { get; set; } = new();
    public List<SelectListItem> Countries { get; set; } = new();
    public List<SelectListItem> UserTypes { get; set; } = new();
    public List<SelectListItem> Occupations { get; set; } = new();
    public List<InterestOption> Interests { get; set; } = new();
    public bool Confirmed { get; set; }
    public bool ShowConfirmModal { get; set; }
}

public record InterestOption(int Id, string Name);

public class TipoUsuarioResponseViewModel
{
    public int user_type_id { get; set; }
    public string? name { get; set; }
}

public class OcupacionResponseViewModel
{
    public int occupation_id { get; set; }
    public string? name { get; set; }
}

public class InteresResponseViewModel
{
    public int interest_id { get; set; }
    public string? name { get; set; }
}
