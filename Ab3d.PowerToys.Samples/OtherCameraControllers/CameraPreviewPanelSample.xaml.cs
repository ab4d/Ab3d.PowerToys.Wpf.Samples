using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Ab3d.PowerToys.Samples.OtherCameraControllers
{
    /// <summary>
    /// Interaction logic for CameraPreviewPanelSample.xaml
    /// </summary>
    public partial class CameraPreviewPanelSample : Page
    {
        GeometryModel3D _defaultCenterObject;
        Material _defaultCenterObjectMaterial;

        public CameraPreviewPanelSample()
        {
            InitializeComponent();

            this.Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs routedEventArgs)
        {
            // Save default center object so it can be later changed and set back
            _defaultCenterObject = CameraPreviewPanel1.CenterObjectModel3D as GeometryModel3D;

            if (_defaultCenterObject != null)
                _defaultCenterObjectMaterial = _defaultCenterObject.Material;
        }

        private void CenterObject_Default_RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (!CenterObject_Default_RadioButton.IsInitialized)
                return;

            _defaultCenterObject.Material = _defaultCenterObjectMaterial;
            CameraPreviewPanel1.CenterObjectModel3D = _defaultCenterObject;
        }

        private void CenterObject_Blue_RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (!CenterObject_Blue_RadioButton.IsInitialized)
                return;

            _defaultCenterObject.Material = new DiffuseMaterial(Brushes.Blue);
            CameraPreviewPanel1.CenterObjectModel3D = _defaultCenterObject;
        }

        private void CenterObject_Box_RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (!CenterObject_Box_RadioButton.IsInitialized)
                return;

            GeometryModel3D newCenterObject;

            // Copy a box form our shown object and use it as a new CameraPreviewPanel center object
            newCenterObject = ((System.Windows.Media.Media3D.Model3DGroup)(((System.Windows.Media.Media3D.ModelVisual3D)(SceneCameraViewport.Children[0])).Content)).Children[4] as GeometryModel3D;
            newCenterObject = newCenterObject.Clone(); // Clone it because CameraPreviewPanel can change the object and we do not want to change the original

            CameraPreviewPanel1.CenterObjectModel3D = newCenterObject;
        }
    }
}
