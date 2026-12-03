using System;
using System.Collections.Generic;
using System.Text;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Media;
using Avalonia.Media.Transformation;
using Avalonia.VisualTree;
using SkiaSharp;

namespace PC_Music_Player.Controls
{
    public class PlayButton: Button
    {
        //Make it pick up the normal Button style key
        protected override Type StyleKeyOverride => typeof(Button);

        public static readonly StyledProperty<double> RadiusProperty = AvaloniaProperty.Register<PlayButton,double>(nameof(Radius), 40);

        public double Radius
        {
            get => GetValue(RadiusProperty);
            set => SetValue(RadiusProperty, value);
        }

        private static readonly IBrush NormalBorder = new SolidColorBrush(Color.FromArgb(0x80, 255, 255, 255)); //transparent white
        private static readonly IBrush HoverBorder = Brushes.White; //opaque white

        private const double HoverScale = 1.08;
        private static readonly TimeSpan Duration = TimeSpan.FromMilliseconds(150);

        private Border? _root;

        public PlayButton()
        {
            Padding = new Avalonia.Thickness(0);
            //TemplatedControl (Button) defaults ClipToBounds to true, which would clip this control's
            //template content to its layout bounds and cut off the zoomed border on hover.
            ClipToBounds = false;
            Background = Brushes.Transparent;
            Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand);
            UpdateSize();
            Template = new FuncControlTemplate<PlayButton>((owner, scope) =>
            {
                var host = new ContentPresenter
                {
                    Name = "ImageHost",

                }.RegisterInNameScope(scope);

                host.Bind(ContentPresenter.ContentProperty, new TemplateBinding(ContentProperty));

                return new Border
                {
                    Name="Root",
                    BorderThickness = new Thickness(4),
                    BorderBrush = NormalBorder,
                    CornerRadius = new CornerRadius(Radius),
                    ClipToBounds = true, //keeps the zoomed image inside the border
                    Background = Brushes.Transparent,

                    RenderTransform = TransformOperations.Parse("scale(1)"),
                    RenderTransformOrigin = RelativePoint.Center,
                    Transitions = new Transitions
                    {
                        new TransformOperationsTransition
                        {
                            Property = Visual.RenderTransformProperty,
                            Duration = Duration
                        },
                        new BrushTransition
                        {
                            Property = Border.BorderBrushProperty,
                            Duration = Duration
                        }
                    },
                    Child=host
                }.RegisterInNameScope(scope);
            });

        }

        protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
        {
            base.OnApplyTemplate(e);
            _root = e.NameScope.Find<Border>("Root");
            UpdateVisuals();
        }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);
            if (change.Property == IsPointerOverProperty)
                UpdateVisuals();
            else if (change.Property == RadiusProperty)
            {
                UpdateSize();
            }
        }

        private void UpdateVisuals()
        {
            if (_root is null) return;
            _root.BorderBrush = IsPointerOver ? HoverBorder : NormalBorder;
            _root.RenderTransform = TransformOperations.Parse(IsPointerOver ? $"scale({HoverScale})" : "scale(1)");
        }

        private void UpdateSize()
        {
            Width = Height = Radius * 2;
            Margin = new Thickness(Radius * (HoverScale - 1) + 2);
            if (_root != null) _root.CornerRadius = new CornerRadius(Radius);
        }

    }
}
