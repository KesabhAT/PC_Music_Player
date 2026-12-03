using System;
using System.Collections.Concurrent;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Converters;
using Avalonia.Data.Converters;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace PC_Music_Player.Controls;


public class CarouselPanel : Panel
{
    static CarouselPanel()
    {
        HeightProperty.OverrideDefaultValue<CarouselPanel>(200);
        WidthProperty.OverrideDefaultValue<CarouselPanel>(400);
        BackgroundProperty.OverrideDefaultValue<CarouselPanel>(Brushes.White);
        CursorProperty.OverrideDefaultValue<CarouselPanel>(new Cursor(StandardCursorType.SizeWestEast));
        AffectsMeasure<CarouselPanel>(DragProperty);
    }

    private Point _startPoint;
    private bool _isDragging;
    private double _drag = 0.0;
    public static readonly DirectProperty<CarouselPanel, double> DragProperty =
        AvaloniaProperty.RegisterDirect<CarouselPanel, double>(nameof(Drag), o => o.Drag, (o, v) => o.Drag = v, unsetValue: 0.0);
    public double Drag
    {
        get => _drag;
        set => SetAndRaise(DragProperty, ref _drag, value);
    }

    public static readonly DirectProperty<CarouselPanel, int> ActiveIndexProperty =
        AvaloniaProperty.RegisterDirect<CarouselPanel, int>(nameof(ActiveIndex), o => o.ActiveIndex, (o, v) => o.ActiveIndex = v, unsetValue: 0, defaultBindingMode: Avalonia.Data.BindingMode.OneWay);

    private int _activeIndex;
    public int ActiveIndex
    {
        get => _activeIndex;
        set
        {
            if (SetAndRaise(ActiveIndexProperty, ref _activeIndex, value))//ensuring that the Drag only changes and invalidates the layout when there is an actual change in the ActiveIndex Property
            {
                _distance = _activeIndex * 100;
                InvalidateMeasure();
            }

        }
    }

    private double _distance = 0;
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        _isDragging = true;
        _drag = 0; //keeping this for the sake of consistency
        _startPoint = e.GetPosition(this);

        e.Pointer.Capture(this);
        e.Handled = true;
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);

        if (!_isDragging)
            return;

        //opposite sign calculation for more intutive distance value, positive distance towards the right and negative distance towards the left 
        Drag = _startPoint.X - e.GetPosition(this).X;
        e.Handled = true;
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);

        if (!_isDragging)
            return;
        EndDrag(e.Pointer);
        e.Handled = true;
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);

        if (_isDragging)
            return;
        _distance = Math.Clamp(_distance - e.Delta.Y * 25 , 0, Math.Max(0, Children.Count - 1) * 100);
        InvalidateMeasure();
        e.Handled = true;
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);

        if (_isDragging)
            EndDrag(null);
    }

    private void EndDrag(IPointer? pointer)
    {
        _isDragging = false;
        pointer?.Capture(null);
        _distance = Math.Clamp(_distance + _drag, 0, Math.Max(0, Children.Count - 1) * 100);
        //PrintNormalizedDrags();// For inspecting normalized drag for each child
                                //Covers case when OnPointerMoved was not triggered between OnPointerPressed and OnPointerReleased
                                //Covers the case when active index is changed when there is a non zero value of drag after OnPointerMoved event
        _drag = 0;
    }


    private double ActiveWidth = 200;
    private double ActiveHeight = 200;

    protected override Size MeasureOverride(Size availableSize)
    {
        if (Children.Count == 0) return default;

        for (var i = 0; i < Children.Count; i++)
        {
            var child = Children[i];

            var distance = GetChildSpecificDistance(_distance, _drag, i);

            var isVisible = Math.Abs(distance) <= 200;
            child.ZIndex = Math.Abs(distance) < 50 ? 2 : Math.Abs(distance) <= 100 ? 1 : 0;
            //flipping the Z index so all images can be seen for testing
            //child.ZIndex = Math.Abs(normalizedDrag) < 100 ? 0 : Math.Abs(normalizedDrag)<=50?1:2;
            child.IsVisible = isVisible;
            if (isVisible)
            {
                child.Measure(new Size(ActiveWidth - Math.Min(Math.Abs(distance), 100), ActiveHeight - Math.Min(Math.Abs(distance), 100)));
            }
        }

        return availableSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (Children.Count == 0) return finalSize;

        for (var i = 0; i < Children.Count; i++)
        {
            var child = Children[i];
            var distance = GetChildSpecificDistance(_distance, _drag, i);

            double revolver = distance;
            if (Math.Abs(distance) > 200)
            {
                child.Arrange(default);
                continue;
            }
            else if (distance < -100 && distance >= -150)
            {
                revolver -= (distance + 100) / 2;
            }
            else if (distance < -150 && distance >= -200)
            {
                revolver -= (distance + 100) / 2 + (distance + 150);
            }
            else if (distance > 100 && distance <= 150)
            {
                revolver -= (distance - 100) / 2;
            }
            else if (distance > 150 && distance <= 200)
            {
                revolver -= (distance - 100) / 2 + (distance - 150);
            }

            var centerX = (finalSize.Width - child.DesiredSize.Width) / 2;
            child.Arrange(new Rect(centerX + revolver, Math.Min(Math.Abs(distance) / 2, 50), child.DesiredSize.Width, child.DesiredSize.Height));
        }
        return finalSize;
    }

    protected override void ChildrenChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        base.ChildrenChanged(sender, e);
        _distance = Math.Min(_distance, (Children.Count - 1) * 100);
    }

    private double GetChildSpecificDistance(double distance, double drag, int index)
    {
        double dragDistance = distance + drag;
        if (dragDistance > (Children.Count - 1) * 100)
            dragDistance = (Children.Count - 1) * 100;
        else if (dragDistance <= 0)
            dragDistance = 0;
        return index * 100 - dragDistance;
    }

    private void PrintNormalizedDrags()
    {
        StringBuilder sb = new StringBuilder().Append("=================")
            .Append(Environment.NewLine).Append("Distance:").Append(_distance).Append(Environment.NewLine);
        for (var i = 0; i < Children.Count; i++)
        {
            var normalizedDrag = GetChildSpecificDistance(_distance, _drag, i);
            if (Math.Abs(normalizedDrag) <= 200)
            {
                sb.Append(i).Append(':').Append(normalizedDrag).Append(Environment.NewLine);
            }
        }

        Debug.Write(sb.ToString());
    }

}

public class ImageNameToBitmapConverter : IValueConverter
{
    private static readonly ConcurrentDictionary<string, Bitmap?> Cache = new();

    private const string Prefix = "avares://avalonia_practice/Assets/Images/";
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not string name || string.IsNullOrWhiteSpace(name))
            return null;

        return Cache.GetOrAdd(name, n =>
        {
            try
            {
                var uri = new Uri(Prefix + n);
                using var stream = AssetLoader.Open(uri);
                return new Bitmap(stream);
            }
            catch
            {
                return null;
            }

        });
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}