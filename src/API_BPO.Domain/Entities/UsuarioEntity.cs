namespace API_BPO.Domain.Entities;

public sealed class UsuarioEntity
{
    public int IdUsuario { get; set; }
    public string? Usuario { get; set; }
    public string? Nombre { get; set; }
    public string? Apellido { get; set; }
    public string? Correo { get; set; }
    public string? Perfil { get; set; }
    public string? IdPersona { get; set; }
    public string? Estado { get; set; }
    public int? IdCargo { get; set; }
    public string? Cargo { get; set; }
    public string? Token { get; set; }
}
