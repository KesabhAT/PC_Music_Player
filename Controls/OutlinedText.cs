using System;
using System.Collections.Generic;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace PC_Music_Player.Controls
{
    public class OutlinedText: Control
    {
        public static readonly StyledProperty<string?> TextProperty = AvaloniaProperty.Register<OutlinedText, string?>(nameof(Text));
        public static readonly StyledProperty<double> FontSizeProperty = AvaloniaProperty.Register<OutlinedText, double>(nameof(FontSize), 32);
        public static readonly StyledProperty<IBrush?> FillProperty = AvaloniaProperty.Register<OutlinedText, IBrush?>(nameof(Fill), Brushes.White);
        public static readonly StyledProperty<IBrush?> StrokeProperty = AvaloniaProperty.Register<OutlinedText, IBrush?>(nameof(Stroke), Brushes.Black);
        public static readonly StyledProperty<double> StrokeThicknessProperty = AvaloniaProperty.Register<OutlinedText, double>(nameof(StrokeThickness), 4);

        public string? Text { get => GetValue(TextProperty); set => SetValue(TextProperty, value); }
        public double FontSize { get => GetValue(FontSizeProperty); set => SetValue(FontSizeProperty, value); }
        public IBrush? Fill { get => GetValue(FillProperty); set => SetValue(FillProperty, value); }
        public IBrush? Stroke { get => GetValue(StrokeProperty); set => SetValue(StrokeProperty, value); }
        public double StrokeThickness { get => GetValue(StrokeThicknessProperty); set => SetValue(StrokeThicknessProperty, value); }

        static OutlinedText()
        {
            AffectsRender<OutlinedText>(TextProperty, FontSizeProperty, FillProperty, StrokeProperty, StrokeThicknessProperty);
            AffectsMeasure<OutlinedText>(TextProperty, FontSizeProperty);
        }

        private FormattedText CreateText() => new FormattedText(Text ?? "", System.Globalization.CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
            new Typeface("Segoe UI, Arial",FontStyle.Normal, FontWeight.Normal), FontSize, Brushes.Black );

        protected override Size MeasureOverride(Size availableSize)
        {
            var ft = CreateText();
            return new Size(ft.Width + StrokeThickness, ft.Height + StrokeThickness);
        }

        public override void Render(DrawingContext context)
        {
            var ft = CreateText();
            var geometry = ft.BuildGeometry(new Point(StrokeThickness / 2, StrokeThickness / 2));
            if (geometry is null) return;

            var pen = new Pen(Stroke, StrokeThickness, lineJoin: PenLineJoin.Round);
            context.DrawGeometry(null, pen, geometry); //outline
            context.DrawGeometry(Fill, null, geometry);
        }
    }
}
