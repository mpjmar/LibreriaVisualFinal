using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace LibreriaVisualFinal_Lib
{
    public class BotonVisual : Button
    {
        static BotonVisual()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(BotonVisual),
                new FrameworkPropertyMetadata(typeof(BotonVisual)));
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            this.Click -= BotonVisual_Click;
            this.Click += BotonVisual_Click;
        }

        private void BotonVisual_Click(object sender, RoutedEventArgs e)
        {
            Random random = new Random();

            byte r = (byte)random.Next(0, 256);
            byte g = (byte)random.Next(0, 256);
            byte b = (byte)random.Next(0, 256);

            Color colorDinamico = System.Windows.Media.Color.FromRgb(r, g, b);
            this.Background = new SolidColorBrush(colorDinamico);
        }
    }
}
