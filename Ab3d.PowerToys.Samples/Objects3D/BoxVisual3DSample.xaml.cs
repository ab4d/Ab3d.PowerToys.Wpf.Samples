using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Media.Media3D;
using Ab3d.PowerToys.Samples.UseCases;
using System.Collections.ObjectModel;
using Ab3d.Common.EventManager3D;

namespace Ab3d.PowerToys.Samples.Objects3D
{
    /// <summary>
    /// Interaction logic for BoxVisual3DSample.xaml
    /// </summary>
    public partial class BoxVisual3DSample : Page
    {
        // True when the sliders are changed from the code (and not by the user)
        private bool _isUpdatingSliders;

        public BoxVisual3DSample()
        {
            InitializeComponent();

            // Note that we have set UseCachedMeshGeometry3DCheckBox on BoxVisual3D to false
            // This means that we will not use cached MeshGeometry3D and change its transformation to set the size of the box,
            // but will instead regenerate the MeshGeometry3D for each box.
            // This is needed because we are showing triangles and normals - we need MeshGeometry3D for that.
            //
            // The BevelAmount and BevelSegments properties are bound to sliders in XAML.
            // The box is beveled only when both are more than 0 and when XCellsCount, YCellsCount and ZCellsCount are all 1
            // (when the box is beveled, the cached MeshGeometry3D is not used).

            this.Loaded += new RoutedEventHandler(BoxVisual3DSample_Loaded);
        }

        void BoxVisual3DSample_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateMaterial();
            UpdateTrianglesAndNormals();

            Camera1.Refresh(); // This will measure the models on the scene and reposition the scene camera
        }


        private void UpdateMaterial()
        {
            DiffuseMaterial material;
            ImageBrush imageBrush;


            material = new DiffuseMaterial();

            if (TextureMaterialCheckBox.IsChecked ?? false)
            {
                imageBrush = new ImageBrush();
                imageBrush.ImageSource = new BitmapImage(new Uri("pack://application:,,,/Resources/10x10-texture.png"));

                if (SemiTransparentMaterialCheckBox.IsChecked ?? false)
                    imageBrush.Opacity = 0.8;

                material.Brush = imageBrush;
            }
            else
            {
                material.Brush = new SolidColorBrush(Color.FromRgb(39, 126, 147));

                if (SemiTransparentMaterialCheckBox.IsChecked ?? false)
                    material.Brush.Opacity = 0.8;
            }

            BoxVisual3D1.Material = material;

            if ((SemiTransparentMaterialCheckBox.IsChecked ?? false) || (TextureMaterialCheckBox.IsChecked ?? false))
                BoxVisual3D1.BackMaterial = material;
        }

        private void UpdateTrianglesAndNormals()
        {
            TrianglesGroup.Children.Clear();


            // When BoxVisual3D.UseCachedMeshGeometry3D is set to true (by default),
            // then a shared MeshGeometry3D with size (1,1,1) and at center position (0,0,0) is used.
            // This MeshGeometry3D is then transformed by a MatrixTransform3D to produce the desired plane.
            // To get the transformed MeshGeometry3D we need to manually transform the Positions and Normals (or set UseCachedMeshGeometry3D to false).
            var boxMeshGeometry3D = BoxVisual3D1.Geometry;
            boxMeshGeometry3D = Ab3d.Utilities.MeshUtils.TransformMeshGeometry3D(boxMeshGeometry3D, BoxVisual3D1.Content.Transform, transformNormals: true);


            if (ShowTrianglesCheckBox.IsChecked ?? false)
            {
                var wireframeModel = Ab3d.Models.WireframeFactory.CreateWireframe(boxMeshGeometry3D, 2, Color.FromRgb(47, 72, 57), MainViewport);

                if (SemiTransparentMaterialCheckBox.IsChecked ?? false)
                    wireframeModel.BackMaterial = wireframeModel.Material;

                TrianglesGroup.Children.Add(wireframeModel);
            }


            NormalsGroup.Children.Clear();

            if (ShowNormalsCheckBox.IsChecked ?? false)
            {
                var normalsModel = Ab3d.Models.WireframeFactory.CreateNormals(boxMeshGeometry3D, 10, 2, Color.FromRgb(179, 140, 57), true, MainViewport);
                NormalsGroup.Children.Add(normalsModel);
            }


            MeshInspector.MeshGeometry3D = BoxVisual3D1.Geometry;
        }

        private void OnMaterialSettingsChanged(object sender, RoutedEventArgs e)
        {
            if (!this.IsLoaded)
                return;

            UpdateMaterial();
        }

        private void OnWireSettingsChanged(object sender, RoutedEventArgs e)
        {
            if (!this.IsLoaded)
                return;

            UpdateTrianglesAndNormals();
        }

        // The box is beveled only when BevelAmount and BevelSegments are bigger than 0 and when all cells counts are 1.
        // When the user changes the bevel sliders so that the bevel would be shown, then set all cells counts to 1.
        private void OnBevelSliderValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!this.IsLoaded || _isUpdatingSliders)
                return;

            if (BevelAmountSlider.Value > 0 && BevelSegmentsSlider.Value > 0)
            {
                _isUpdatingSliders = true;

                try
                {
                    XCellsCountSlider.Value = 1;
                    YCellsCountSlider.Value = 1;
                    ZCellsCountSlider.Value = 1;
                }
                finally
                {
                    _isUpdatingSliders = false;
                }
            }
        }

        // When the user changes any cells count, then turn off the bevel (the bevel cannot be used with more than one cell)
        private void OnCellsCountSliderValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!this.IsLoaded || _isUpdatingSliders)
                return;

            _isUpdatingSliders = true;

            try
            {
                BevelAmountSlider.Value = 0;
            }
            finally
            {
                _isUpdatingSliders = false;
            }
        }

        private void BoxVisual3D1_GeometryChanged(object sender, EventArgs e)
        {
            if (!this.IsLoaded)
                return;

            UpdateTrianglesAndNormals();
        }
    }
}
