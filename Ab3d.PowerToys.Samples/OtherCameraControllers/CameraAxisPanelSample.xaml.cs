using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Ab3d.PowerToys.Samples.OtherCameraControllers
{
    /// <summary>
    /// Interaction logic for CameraAxisPanelSample.xaml
    /// </summary>
    public partial class CameraAxisPanelSample : Page
    {
        public CameraAxisPanelSample()
        {
            InitializeComponent();
        }

        private void ShowColoredAxisCheckBox_CheckedChanged(object sender, RoutedEventArgs e)
        {
            if (!this.IsLoaded)
                return;

            if (ShowColoredAxisCheckBox.IsChecked ?? false)
            {
                // Set back the default colors
                // Note the similarity: RGB = XYZ (Red = X, Green = Y, Blue = Z)
                CameraAxisPanel1.XAxisColor = Colors.Red;
                CameraAxisPanel1.YAxisColor = Colors.Green;
                CameraAxisPanel1.ZAxisColor = Colors.Blue;
            }
            else
            {
                Color singleColor;

                if (CameraAxisPanel1.Is3DAxesShown)
                    singleColor = Colors.Silver;
                else
                    singleColor = Colors.Black;

                CameraAxisPanel1.XAxisColor = singleColor;
                CameraAxisPanel1.YAxisColor = singleColor;
                CameraAxisPanel1.ZAxisColor = singleColor;
            }
        }

        private void IsZUpCheckBox_CheckedChanged(object sender, RoutedEventArgs e)
        {
            if (!this.IsLoaded)
                return;

            if (IsZUpCheckBox.IsChecked ?? false)
            {
                // Set the axes so they show left handed coordinate system such Autocad (with z up)
                // Note: WPF uses right handed coordinate system (such as OpenGL)
                //       DirectX also uses left handed coordinate system with y up
                CameraAxisPanel1.CustomizeAxes(new Vector3D(1, 0, 0),  "X", Colors.Red,
                                               new Vector3D(0, 1, 0),  "Z", Colors.Green,
                                               new Vector3D(0, 0, -1), "Y", Colors.Blue);
            }
            else
            {
                // Reset to default Y-up
                CameraAxisPanel1.CustomizeAxes(new Vector3D(1, 0, 0), "X", Colors.Red,
                                               new Vector3D(0, 1, 0), "Y", Colors.Green,
                                               new Vector3D(0, 0, 1), "Z", Colors.Blue);
            }
        }

        private void SizeComboBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!this.IsLoaded)
                return;

            var comboBoxItem = SizeComboBox.SelectedItem as ComboBoxItem;
            if (comboBoxItem != null)
            {
                var size = Int32.Parse((string)comboBoxItem.Content);

                CameraAxisPanel1.Width = size;
                CameraAxisPanel1.Height = size;
            }
        }

        private void FontSizeComboBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!this.IsLoaded)
                return;

            var comboBoxItem = FontSizeComboBox.SelectedItem as ComboBoxItem;
            if (comboBoxItem != null)
                CameraAxisPanel1.FontSize = Int32.Parse((string)comboBoxItem.Content);
        }
    }
}
