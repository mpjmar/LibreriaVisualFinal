using System.Windows;
using System.Windows.Controls;

namespace LibreriaVisualFinal_Lib
{
    public partial class VisorProgreso : UserControl
    {
        public VisorProgreso()
        {
            InitializeComponent();
        }

        public string MensajeAccion
        {
            get { return (string)GetValue(MensajeAccionProperty); }
            set { SetValue(MensajeAccionProperty, value); }
        }

        public static readonly DependencyProperty MensajeAccionProperty =
            DependencyProperty.Register(
                "MensajeAccion",
                typeof(string),
                typeof(VisorProgreso),
                new PropertyMetadata("Esperando interacción..."));

        public double ProgresoValor
        {
            get { return (double)GetValue(ProgresoValorProperty); }
            set { SetValue(ProgresoValorProperty, value); }
        }

        public static readonly DependencyProperty ProgresoValorProperty =
            DependencyProperty.Register(
                "ProgresoValor",
                typeof(double),
                typeof(VisorProgreso),
                new PropertyMetadata(0.0));
    }
}
