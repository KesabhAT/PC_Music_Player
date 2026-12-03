using System;
using Avalonia;
using Avalonia.Controls;

namespace PC_Music_Player.Controls;

/// <summary>
/// Lays out the playlist as a three-item carousel. The active item is displayed in the
/// centre at full size, while the previous and next items are shown at a smaller size on
/// either side. All other items are hidden.
/// </summary>
public class PlaylistCarouselPanel : Panel
{
    private const double CenterWidthRatio = 0.42;
    private const double MaxCenterWidth = 220;
    private const double SideWidthRatio = 0.66;
    private const double OverlapRatio = 0.16;
    private const double CenterHeight = 100;
    private const double SideHeightRatio = 0.64;
    private const double FallbackWidth = 500;

    public static readonly StyledProperty<int> ActiveIndexProperty =
        AvaloniaProperty.Register<PlaylistCarouselPanel, int>(nameof(ActiveIndex), -1);

    public int ActiveIndex
    {
        get => GetValue(ActiveIndexProperty);
        set => SetValue(ActiveIndexProperty, value);
    }

    static PlaylistCarouselPanel()
    {
        AffectsMeasure<PlaylistCarouselPanel>(ActiveIndexProperty);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        if (Children.Count == 0)
        {
            return default;
        }

        var centerIndex = GetCenterIndex();
        var layout = CalculateLayout(double.IsFinite(availableSize.Width) ? availableSize.Width : FallbackWidth);
        var centerSize = new Size(layout.CenterWidth, CenterHeight);
        var sideSize = new Size(layout.SideWidth, layout.SideHeight);

        for (var i = 0; i < Children.Count; i++)
        {
            var child = Children[i];
            var isVisible = Math.Abs(i - centerIndex) <= 1;

            child.IsVisible = isVisible;
            child.ZIndex = i == centerIndex ? 1 : 0;

            if (isVisible)
            {
                child.Measure(i == centerIndex ? centerSize : sideSize);
            }
        }

        return new Size(layout.TotalWidth, CenterHeight);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (Children.Count == 0)
        {
            return finalSize;
        }

        var centerIndex = GetCenterIndex();
        var layout = CalculateLayout(finalSize.Width);
        var centerX = (finalSize.Width - layout.CenterWidth) / 2;
        var centerY = (finalSize.Height - CenterHeight) / 2;

        for (var i = 0; i < Children.Count; i++)
        {
            var child = Children[i];
            if (Math.Abs(i - centerIndex) > 1)
            {
                child.Arrange(default);
                continue;
            }

            if (i == centerIndex)
            {
                child.Arrange(new Rect(centerX, centerY, layout.CenterWidth, CenterHeight));
            }
            else if (i == centerIndex - 1)
            {
                var previousX = centerX - layout.SideWidth + layout.Overlap;
                var sideY = (finalSize.Height - layout.SideHeight) / 2;
                child.Arrange(new Rect(previousX, sideY, layout.SideWidth, layout.SideHeight));
            }
            else
            {
                var nextX = centerX + layout.CenterWidth - layout.Overlap;
                var sideY = (finalSize.Height - layout.SideHeight) / 2;
                child.Arrange(new Rect(nextX, sideY, layout.SideWidth, layout.SideHeight));
            }
        }

        return finalSize;
    }

    private int GetCenterIndex()
    {
        if (Children.Count == 0)
        {
            return -1;
        }

        return ActiveIndex < 0 ? 0 : Math.Min(ActiveIndex, Children.Count - 1);
    }

    private static LayoutMetrics CalculateLayout(double width)
    {
        if (!double.IsFinite(width) || width <= 0)
        {
            width = FallbackWidth;
        }

        var centerWidth = Math.Min(MaxCenterWidth, width * CenterWidthRatio);
        var sideWidth = centerWidth * SideWidthRatio;
        var overlap = centerWidth * OverlapRatio;
        var totalWidth = centerWidth + (2 * sideWidth) - (2 * overlap);
        var sideHeight = CenterHeight * SideHeightRatio;

        return new LayoutMetrics(centerWidth, sideWidth, overlap, totalWidth, sideHeight);
    }

    private readonly record struct LayoutMetrics(
        double CenterWidth,
        double SideWidth,
        double Overlap,
        double TotalWidth,
        double SideHeight);
}
