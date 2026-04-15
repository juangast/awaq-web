namespace web.Models;

public class PostulantResponseViewModel
{
    public int postulant_id { get; set; }
    public string? first_name { get; set; }
    public string? last_name { get; set; }
    public string? email { get; set; }
    public string? phone_number { get; set; }
    public string? birth_date { get; set; }
    public int? city_id { get; set; }
    public string? nombre_ciudad { get; set; }
    public int? country_id { get; set; }
    public string? nombre_pais { get; set; }
}

public class PaisResponseViewModel
{
    public int country_id { get; set; }
    public string? name { get; set; }
}

public class CiudadResponseViewModel
{
    public int city_id { get; set; }
    public string? name { get; set; }
}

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
