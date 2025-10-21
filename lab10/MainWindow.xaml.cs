using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace WpfAppLab10
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            AnimatedButton.MouseEnter += AnimatedButton_MouseEnter;
            AnimatedButton.MouseLeave += AnimatedButton_MouseLeave;
        }

        private void AnimatedButton_MouseEnter(object sender, MouseEventArgs e)
        {
            // Анімація обертання на 15°
            var rotateAnimation = new DoubleAnimation
            {
                To = 15,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };

            (AnimatedButton.RenderTransform as RotateTransform)
                ?.BeginAnimation(System.Windows.Media.RotateTransform.AngleProperty, rotateAnimation);

            // Анімація збільшення кнопки
            var scaleAnimation = new DoubleAnimation
            {
                To = 1.1,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };

            AnimatedButton.RenderTransformOrigin = new Point(0.5, 0.5);
            var transformGroup = new System.Windows.Media.TransformGroup();
            transformGroup.Children.Add(new RotateTransform(0, 90, 35));
            transformGroup.Children.Add(new System.Windows.Media.ScaleTransform(1, 1));
            AnimatedButton.RenderTransform = transformGroup;

            (transformGroup.Children[0] as RotateTransform)
                ?.BeginAnimation(System.Windows.Media.RotateTransform.AngleProperty, rotateAnimation);

            (transformGroup.Children[1] as System.Windows.Media.ScaleTransform)
                ?.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleXProperty, scaleAnimation);
            (transformGroup.Children[1] as System.Windows.Media.ScaleTransform)
                ?.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleYProperty, scaleAnimation);
        }

        private void AnimatedButton_MouseLeave(object sender, MouseEventArgs e)
        {
            // Повертаємо у початкове положення
            var rotateAnimation = new DoubleAnimation
            {
                To = 0,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };

            var scaleAnimation = new DoubleAnimation
            {
                To = 1,
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };

            if (AnimatedButton.RenderTransform is System.Windows.Media.TransformGroup tg)
            {
                (tg.Children[0] as RotateTransform)
                    ?.BeginAnimation(System.Windows.Media.RotateTransform.AngleProperty, rotateAnimation);

                (tg.Children[1] as System.Windows.Media.ScaleTransform)
                    ?.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleXProperty, scaleAnimation);
                (tg.Children[1] as System.Windows.Media.ScaleTransform)
                    ?.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleYProperty, scaleAnimation);
            }
        }
    }
}


