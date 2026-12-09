using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using PromedioApp.Models;

namespace PromedioApp.ViewModels
{
    public class PromedioViewModel : INotifyPropertyChanged
    {
        private string _calificacion1Texto;
        private string _calificacion2Texto;
        private string _calificacion3Texto;
        private string _promedioResultado;
        private string _nivelResultado;
        private string _mensajeError;

        public string Calificacion1Texto
        {
            get => _calificacion1Texto;
            set { _calificacion1Texto = value; OnPropertyChanged(); }
        }

        public string Calificacion2Texto
        {
            get => _calificacion2Texto;
            set { _calificacion2Texto = value; OnPropertyChanged(); }
        }

        public string Calificacion3Texto
        {
            get => _calificacion3Texto;
            set { _calificacion3Texto = value; OnPropertyChanged(); }
        }

        public string PromedioResultado
        {
            get => _promedioResultado;
            set { _promedioResultado = value; OnPropertyChanged(); }
        }

        public string NivelResultado
        {
            get => _nivelResultado;
            set { _nivelResultado = value; OnPropertyChanged(); }
        }

        public string MensajeError
        {
            get => _mensajeError;
            set { _mensajeError = value; OnPropertyChanged(); }
        }

        public ICommand CalcularCommand { get; }

        public PromedioViewModel()
        {
            CalcularCommand = new Command(Calcular);
        }

        private void Calcular()
        {
            // Limpiamos resultados anteriores para evitar confusiones si hay error
            PromedioResultado = string.Empty;
            NivelResultado = string.Empty;
            MensajeError = string.Empty;

            // Validar que no estén vacíos y sean números
            bool esNum1 = double.TryParse(Calificacion1Texto, out double c1);
            bool esNum2 = double.TryParse(Calificacion2Texto, out double c2);
            bool esNum3 = double.TryParse(Calificacion3Texto, out double c3);

            if (!esNum1 || !esNum2 || !esNum3)
            {
                MensajeError = "Por favor, ingresa solo números válidos en los tres campos.";
                return;
            }

            // Validar rango entre 0 y 10
            if (c1 < 0 || c1 > 10 || c2 < 0 || c2 > 10 || c3 < 0 || c3 > 10)
            {
                MensajeError = "Las calificaciones deben estar entre 0 y 10.";
                return;
            }

            // Usar el Model para calcular
            CalificacionModel modelo = new CalificacionModel
            {
                Calificacion1 = c1,
                Calificacion2 = c2,
                Calificacion3 = c3
            };

            double promedio = modelo.CalcularPromedio();

            // Determinar el nivel usando el promedio completo (sin redondear)
            if (promedio < 7)
                NivelResultado = "Nivel: No acreditado";
            else if (promedio < 8)
                NivelResultado = "Nivel: Suficiente";
            else if (promedio < 9)
                NivelResultado = "Nivel: Bueno";
            else
                NivelResultado = "Nivel: Excelente";

            // Mostrar el promedio redondeado a 2 decimales
            PromedioResultado = $"Promedio: {promedio:F2}";
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string nombrePropiedad = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombrePropiedad));
        }
    }
}