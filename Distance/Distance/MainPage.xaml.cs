using System.Globalization;

namespace Distance
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCalcularDistanciaClicked(object sender, EventArgs e)
        {
            labelMensagem.IsVisible = false;

            if (!TentarConverter(entryX1.Text, out double x1) ||
                !TentarConverter(entryY1.Text, out double y1) ||
                !TentarConverter(entryX2.Text, out double x2) ||
                !TentarConverter(entryY2.Text, out double y2))
            {
                MostrarErro("Preencha todos os campos com valores numéricos válidos.");
                return;
            }

            double distancia = Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));

            labelDistancia.Text = distancia.ToString("F2", CultureInfo.InvariantCulture);
        }

        private void OnIrParaBhaskaraClicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync($"//{nameof(BhaskaraPage)}");
        }

        private static bool TentarConverter(string? texto, out double valor)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                valor = 0;
                return false;
            }

            return double.TryParse(texto, NumberStyles.Any, CultureInfo.InvariantCulture, out valor)
                || double.TryParse(texto, NumberStyles.Any, CultureInfo.CurrentCulture, out valor);
        }

        private void MostrarErro(string mensagem)
        {
            labelMensagem.Text = mensagem;
            labelMensagem.IsVisible = true;
            labelDistancia.Text = "—";
        }
    }
}
