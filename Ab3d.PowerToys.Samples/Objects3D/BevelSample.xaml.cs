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
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Ab3d.Common;
using Ab3d.Meshes;
using Ab3d.Visuals;

namespace Ab3d.PowerToys.Samples.Objects3D
{
    /// <summary>
    /// Interaction logic for BevelSample.xaml
    /// </summary>
    public partial class BevelSample : Page
    {
        private Point[] _shapePositions;
        private MaterialGroup _material;

        public BevelSample()
        {
            InitializeComponent();


            _shapePositions = new Point[]
            {
                new Point(-30, -30),
                new Point(30, -30),
                new Point(30, 30),
                new Point(-30, 30),
            };

            _material = new MaterialGroup();
            _material.Children.Add(new DiffuseMaterial(Brushes.Silver));
            _material.Children.Add(new SpecularMaterial(Brushes.White, 32));
            
            
            AddBeveledBox(position: new Point3D(-200, 0, 0), bevelAmount: 0, bevelSegments: 0, infoText: "BoxVisual3D:\nNo bevel");
            AddBeveledBox(position: new Point3D(-100, 0, 0), bevelAmount: 5, bevelSegments: 1, infoText: "BoxVisual3D:\nBevelSegments: 1");
            AddBeveledBox(position: new Point3D(0, 0, 0),    bevelAmount: 10, bevelSegments: 6, infoText: "BoxVisual3D:\nBevelSegments: 6");
            AddBeveledBox(position: new Point3D(100, 0, 0),  bevelAmount: 20, bevelSegments: 10, infoText: "BoxVisual3D:\nBevelAmount: 20", customSize: new Size3D(40, 60, 40));
            
            AddExtrudedBeveledMesh(position: new Point3D(-200, 120, 0), infoText: "ExtrudedMesh:\nOnly topBevel",
                                   bottomBevel: null, 
                                   topBevel: new BevelSettings(amount: 10, segments: 10, profile: 0.5, bevelVerticalEdges: false));
            
            AddExtrudedBeveledMesh(position: new Point3D(-100, 120, 0), infoText: "ExtrudedMesh:\nbottom & top bevel",
                                   bottomBevel: new BevelSettings(amount: 10, segments: 10, profile: 0.5, bevelVerticalEdges: false), 
                                   topBevel: new BevelSettings(amount: 10, segments: 10, profile: 0.5, bevelVerticalEdges: false));
            
            AddExtrudedBeveledMesh(position: new Point3D(0, 120, 0), infoText: "ExtrudedMesh:\nbevelVerticalEdges",
                                   bottomBevel: new BevelSettings(amount: 10, segments: 10, profile: 0.5, bevelVerticalEdges: true), 
                                   topBevel: new BevelSettings(amount: 10, segments: 10, profile: 0.5, bevelVerticalEdges: true));
            
            AddExtrudedBeveledMesh(position: new Point3D(100, 120, 0), infoText: "ExtrudedMesh:\nprofile: 0.1",
                                   bottomBevel: new BevelSettings(amount: 10, segments: 10, profile: 0.1, bevelVerticalEdges: true), 
                                   topBevel: new BevelSettings(amount: 10, segments: 10, profile: 0.1, bevelVerticalEdges: true));
        }


        private void AddBeveledBox(Point3D position, double bevelAmount, int bevelSegments, string infoText, Size3D? customSize = null)
        {
            var boxVisual3D = new BoxVisual3D()
            {
                CenterPosition = position,
                Size = customSize ?? new Size3D(60, 60, 60),
                Material = _material,
                BevelAmount = bevelAmount,
                BevelSegments = bevelSegments
            };
            
            MainViewport.Children.Add(boxVisual3D);


            var textBlockVisual3D = new TextBlockVisual3D()
            {
                Position = position + new Vector3D(0, -30, 80),
                PositionType = PositionTypes.Bottom,
                Foreground = Brushes.Yellow,
                Background = Brushes.Black,
                BorderBrush = Brushes.White,
                BorderThickness = new Thickness(1),
                TextPadding = new Thickness(5, 3, 5, 3),
                Size = new Size(0, 30),
                UpDirection = new Vector3D(0, 0.4, -1),
                Text = infoText
            };

            MainViewport.Children.Add(textBlockVisual3D);
        }

        private void AddExtrudedBeveledMesh(Point3D position, string infoText, BevelSettings bottomBevel = null, BevelSettings topBevel = null)
        {
            var extrudedMesh = Mesh3DFactory.CreateExtrudedMeshGeometry(
                positions: _shapePositions, 
                isSmooth: true,
                modelOffset: position.ToVector3D(), 
                extrudeVector: new Vector3D(0, 60, 0), 
                shapeYVector: new Vector3D(0, 0, 1), 
                textureCoordinatesGenerationType: ExtrudeTextureCoordinatesGenerationType.None,
                addBottomTriangles: true, 
                addTopTriangles: true,
                bottomBevel: bottomBevel,
                topBevel: topBevel);

            var geometryModel3D = new GeometryModel3D(extrudedMesh, _material);
            
            MainViewport.Children.Add(geometryModel3D.CreateModelVisual3D());


            var textBlockVisual3D = new TextBlockVisual3D()
            {
                Position = position + new Vector3D(0, 0, 80),
                PositionType = PositionTypes.Bottom,
                Foreground = Brushes.Yellow,
                Background = Brushes.Black,
                BorderBrush = Brushes.White,
                BorderThickness = new Thickness(1),
                TextPadding = new Thickness(5, 3, 5, 3),
                Size = new Size(0, 30),
                UpDirection = new Vector3D(0, 0.4, -1),
                Text = infoText
            };

            MainViewport.Children.Add(textBlockVisual3D);
        }
    }
}
