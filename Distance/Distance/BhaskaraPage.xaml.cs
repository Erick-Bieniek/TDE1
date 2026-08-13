using System.Globalization;

namespace Distance
{
    public partial class BhaskaraPage : ContentPage
    {
        public BhaskaraPage()
        {
            InitializeComponent();
        }

        private void OnCalcularRaizesClicked(object sender, EventArgs e)
        {
            labelMensagem.IsVisible = false;

            if (!TentarConverter(entryA.Text, out double a) ||
                !TentarConverter(entryB.Text, out double b) ||
                !TentarConverter(entryC.Text, out double c))
            {
                MostrarErro("Preencha todos os campos com valores numéricos válidos.");
                return;
            }

            if (a == 0)
            {
                MostrarErro("O coeficiente A não pode ser zero (a equação deixaria de ser do 2º grau).");
                return;
            }

            double delta = Math.Pow(b, 2) - 4 * a * c;
            labelDelta.Text = delta.ToString("F2", CultureInfo.InvariantCulture);

            if (delta < 0)
            {
                labelRaizes.Text = "A equação não possui raízes reais";
            }
            else if (delta == 0)
            {
                double x = -b / (2 * a);
                labelRaizes.Text = $"X = {x:F2}";
            }
            else
            {
                double raizDelta = Math.Sqrt(delta);
                double x1 = (-b + raizDelta) / (2 * a);
                double x2 = (-b - raizDelta) / (2 * a);
                labelRaizes.Text = $"X1 = {x1:F2}  |  X2 = {x2:F2}";
            }
        }

        private void OnIrParaDistanciaClicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync("//MainPage");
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
            labelDelta.Text = "—";
            labelRaizes.Text = "—";
        }
    }
}
