namespace ValidadorDNI.Models;

public interface IDocumento
{
    public string Numero { get; set; }
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public string FechaExpedicion { get; }
    public bool EsValido();
    public char LetraCorrecta();
}
