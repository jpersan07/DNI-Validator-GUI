using System;
using ValidadorDNI.Models;

public class Documento : IDocumento
{
  const string ordenLetras = "TRWAGMYFPDXBNJZSQVHLCKE";
  public string Numero { get; set; } = string.Empty;
  public string Nombre { get; set; } = string.Empty;
  public string Apellido { get; set; } = string.Empty;

  public string FechaExpedicion
  {
    get
    {
      return DateTime.Now.ToString();
    }
  }

  public bool EsValido()
  {
    string soloDigitos = Numero.Substring(0, 8);
    int digitos = int.Parse(soloDigitos);
    int comprobarLetra = digitos % 23;

    if (Numero[8] == ordenLetras[comprobarLetra])
      return true;
    else
      return false;

// return LetraCorrecta() == Numero[8];
  }

  public char LetraCorrecta()
  {
    int resto = int.Parse(Numero.Substring(0, 8)) % 23;
    return ordenLetras[resto];
  }
}