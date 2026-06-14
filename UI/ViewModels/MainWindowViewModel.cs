using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace UI.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
  [ObservableProperty]
  private string _labelTituloVentana = "";

  [ObservableProperty]
  private string _labelTitulo = "";

  [ObservableProperty]
  private string _labelNumDni = "";

  [ObservableProperty]
  private string _labelNombre = "";

  [ObservableProperty]
  private string _labelApellido = "";

  [ObservableProperty]
  private string _labelValidar = "";

  [ObservableProperty]
  private string _labelLimpiar = "";

  [ObservableProperty]
  private string _labelMenuIdioma = "";

  [ObservableProperty]
  private string _labelMenuEspanol = "";

  [ObservableProperty]
  private string _labelMenuIngles = "";

  [ObservableProperty]
  private string _numeroSinLetra = "";

  [ObservableProperty]
  private string _letraIntroducida = "";

  [ObservableProperty]
  private string _nombre = "";

  [ObservableProperty]
  private string _apellido = "";

  [ObservableProperty]
  private string _mensajeResultado = "";

  [ObservableProperty]
  private string _mensajeLetra = "";

  [ObservableProperty]
  private string _fechaExpedicion = "";

  // Estado e idioma
  [ObservableProperty]
  private string _lblEstado = "Idioma seleccionado: ES";

  [ObservableProperty]
  private bool _enEspanol = true;

  [ObservableProperty]
  private IBrush _colorResultado = Brushes.Black;

  [RelayCommand]
  private void CmdValidar()
  {
    var doc = new Documento();
    doc.Numero = NumeroSinLetra + LetraIntroducida;
    doc.Nombre = Nombre;
    doc.Apellido = Apellido;

    if (doc.EsValido())
    {
      MensajeResultado = "DNI Válido";        // el TextBlock lo muestra
      ColorResultado = Brushes.Green;
      MensajeLetra = "";
    }
    else
    {
      MensajeResultado = "DNI No Válido";
      ColorResultado = Brushes.Red;
      MensajeLetra = $"La letra correcta sería: {doc.LetraCorrecta()}";
    }

    FechaExpedicion = doc.FechaExpedicion;
  }

  [RelayCommand]
  private void CmdLimpiar()
  {
    NumeroSinLetra = "";
    LetraIntroducida = "";
    Nombre = "";
    Apellido = "";
  }
}
