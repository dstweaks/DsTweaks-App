using System.Collections.Specialized;
using System.Windows;
using System.Windows.Media;

namespace DsTweaksNative.Controls;

public sealed class Sparkline : FrameworkElement
{
    public static readonly DependencyProperty ValuesProperty = DependencyProperty.Register(
        nameof(Values), typeof(IEnumerable<double>), typeof(Sparkline),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, OnValuesChanged));

    public static readonly DependencyProperty StrokeProperty = DependencyProperty.Register(
        nameof(Stroke), typeof(Brush), typeof(Sparkline),
        new FrameworkPropertyMetadata(Brushes.MediumPurple, FrameworkPropertyMetadataOptions.AffectsRender));

    public IEnumerable<double>? Values
    {
        get => (IEnumerable<double>?)GetValue(ValuesProperty);
        set => SetValue(ValuesProperty, value);
    }

    public Brush Stroke
    {
        get => (Brush)GetValue(StrokeProperty);
        set => SetValue(StrokeProperty, value);
    }

    private INotifyCollectionChanged? _observable;

    private static void OnValuesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var control = (Sparkline)d;
        if (control._observable is not null)
            control._observable.CollectionChanged -= control.OnCollectionChanged;

        control._observable = e.NewValue as INotifyCollectionChanged;
        if (control._observable is not null)
            control._observable.CollectionChanged += control.OnCollectionChanged;

        control.InvalidateVisual();
    }

    private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) => InvalidateVisual();

    protected override void OnRender(DrawingContext drawingContext)
    {
        base.OnRender(drawingContext);
        var values = Values?.ToArray();
        if (values is null || values.Length < 2) return;

        var width = ActualWidth;
        var height = ActualHeight;
        if (width <= 2 || height <= 2) return;

        var min = values.Min();
        var max = values.Max();
        if (max - min < 0.5)
        {
            max = min + 1;
        }

        var padding = 2.0;
        var usableWidth = Math.Max(1, width - padding * 2);
        var usableHeight = Math.Max(1, height - padding * 2);
        var step = usableWidth / (values.Length - 1);

        var geometry = new StreamGeometry();
        using (var context = geometry.Open())
        {
            for (var i = 0; i < values.Length; i++)
            {
                var x = padding + step * i;
                var normalized = (values[i] - min) / (max - min);
                var y = padding + usableHeight - normalized * usableHeight;
                if (i == 0) context.BeginFigure(new Point(x, y), isFilled: false, isClosed: false);
                else context.LineTo(new Point(x, y), isStroked: true, isSmoothJoin: true);
            }
        }
        geometry.Freeze();

        var pen = new Pen(Stroke, 1.4)
        {
            LineJoin = PenLineJoin.Round,
            StartLineCap = PenLineCap.Round,
            EndLineCap = PenLineCap.Round
        };
        pen.Freeze();
        drawingContext.DrawGeometry(null, pen, geometry);
    }
}
