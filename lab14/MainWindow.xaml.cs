using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace lab14
{
    public partial class MainWindow : Window
    {
        private double _mapScale = 1.0;
        private const double ScaleStep = 0.1;
        private Image _mapImage;

        private Point _startMousePos;
        private bool _isDragging = false;

        public MainWindow()
        {
            InitializeComponent();

            _mapImage = new Image
            {
                Source = new BitmapImage(new Uri("map.jpg", UriKind.Relative)),
                RenderTransformOrigin = new Point(0.5, 0.5)
            };

            // Додаємо Image у ScrollViewer
            MapContainer.Content = _mapImage;

            // Події для перетягування мишкою
            _mapImage.MouseLeftButtonDown += MapImage_MouseLeftButtonDown;
            _mapImage.MouseMove += MapImage_MouseMove;
            _mapImage.MouseLeftButtonUp += MapImage_MouseLeftButtonUp;
        }

        private void ZoomIn_Click(object sender, RoutedEventArgs e)
        {
            _mapScale += ScaleStep;
            ApplyScale();
        }

        private void ZoomOut_Click(object sender, RoutedEventArgs e)
        {
            if (_mapScale > ScaleStep)
            {
                _mapScale -= ScaleStep;
                ApplyScale();
            }
        }

        private void ResetZoom_Click(object sender, RoutedEventArgs e)
        {
            _mapScale = 1.0;
            ApplyScale();
        }

        private void ApplyScale()
        {
            if (_mapImage != null)
            {
                _mapImage.RenderTransform = new ScaleTransform(_mapScale, _mapScale);
            }
        }

        // Масштабування коліщатком миші
        private void MapContainer_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (e.Delta > 0)
                _mapScale += ScaleStep;
            else if (_mapScale > ScaleStep)
                _mapScale -= ScaleStep;

            ApplyScale();
        }

        // Початок перетягування
        private void MapImage_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _startMousePos = e.GetPosition(MapContainer);
            _isDragging = true;
            _mapImage.CaptureMouse();
        }

        // Переміщення при перетягуванні
        private void MapImage_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragging)
            {
                Point currentPos = e.GetPosition(MapContainer);
                double dx = currentPos.X - _startMousePos.X;
                double dy = currentPos.Y - _startMousePos.Y;

                MapContainer.ScrollToHorizontalOffset(MapContainer.HorizontalOffset - dx);
                MapContainer.ScrollToVerticalOffset(MapContainer.VerticalOffset - dy);

                _startMousePos = currentPos;
            }
        }

        // Кінець перетягування
        private void MapImage_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            _isDragging = false;
            _mapImage.ReleaseMouseCapture();
        }
    }
}









