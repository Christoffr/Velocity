using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Velocity.Views;

public static class ChartRenderer
{
    private static readonly Brush LineBrush = new SolidColorBrush(Color.FromRgb(0x4F, 0x46, 0xE5));
    private static readonly Brush IdealBrush = new SolidColorBrush(Color.FromRgb(160, 160, 160));
    private static readonly Brush TextBrush = new SolidColorBrush(Color.FromRgb(70, 70, 70));

    public static void RenderVelocity(Canvas canvas, IReadOnlyList<(string Label, int Value)> data)
    {
        canvas.Children.Clear();
        double w = canvas.ActualWidth, h = canvas.ActualHeight;
        if (w < 80 || h < 80 || data.Count == 0) return;

        const double left = 45, right = 10, top = 18, bottom = 26;
        double plotW = w - left - right, plotH = h - top - bottom;
        int max = Math.Max(1, data.Max(d => d.Value));
        double slot = plotW / data.Count;
        double barW = Math.Clamp(slot * 0.6, 8, 80);

        AddLine(canvas, left, top + plotH, left + plotW, top + plotH, IdealBrush, 1);

        for (int i = 0; i < data.Count; i++)
        {
            var (label, value) = data[i];
            double barH = value / (double)max * plotH;
            double cx = left + slot * (i + 0.5);
            double x = cx - barW / 2;
            double y = top + plotH - barH;
            if (value > 0)
            {
                var bar = new Rectangle { Width = barW, Height = barH, Fill = LineBrush };
                Canvas.SetLeft(bar, x);
                Canvas.SetTop(bar, y);
                canvas.Children.Add(bar);
            }
            AddText(canvas, value.ToString(), cx, y - 16, center: true);
            AddText(canvas, label, cx, top + plotH + 6, center: true);
        }

        for (int t = 0; t <= 4; t++)
        {
            int v = max * t / 4;
            double y = top + plotH - plotH * t / 4.0;
            AddText(canvas, v.ToString(), left - 6, y - 8, rightAlign: true);
        }
    }

    public static void RenderBurndown(Canvas canvas, int totalPoints, IReadOnlyList<(DateTime Day, double Remaining)> actual)
    {
        canvas.Children.Clear();
        double w = canvas.ActualWidth, h = canvas.ActualHeight;
        if (w < 80 || h < 80 || actual.Count < 2) return;

        const double left = 45, right = 10, top = 18, bottom = 26;
        double plotW = w - left - right, plotH = h - top - bottom;
        int max = Math.Max(1, totalPoints);
        int days = actual.Count - 1;

        double X(double day) => left + day / days * plotW;
        double Y(double v) => top + plotH - v / max * plotH;

        AddLine(canvas, X(0), Y(max), X(days), Y(0), IdealBrush, 1, dashed: true);

        var poly = new Polyline { Stroke = LineBrush, StrokeThickness = 2 };
        for (int i = 0; i < actual.Count; i++)
            poly.Points.Add(new Point(X(i), Y(Math.Max(0, actual[i].Remaining))));
        canvas.Children.Add(poly);

        int step = Math.Max(1, (int)Math.Ceiling(days / 8.0));
        for (int i = 0; i <= days; i += step)
            AddText(canvas, actual[i].Day.ToString("MM-dd"), X(i), top + plotH + 6, center: true);

        for (int t = 0; t <= 4; t++)
        {
            double v = max * t / 4.0;
            AddText(canvas, ((int)Math.Round(v)).ToString(), left - 6, Y(v) - 8, rightAlign: true);
        }
    }

    private static void AddLine(Canvas canvas, double x1, double y1, double x2, double y2,
        Brush stroke, double thickness, bool dashed = false)
    {
        var line = new Line { X1 = x1, Y1 = y1, X2 = x2, Y2 = y2, Stroke = stroke, StrokeThickness = thickness };
        if (dashed) line.StrokeDashArray = new DoubleCollection { 4, 3 };
        canvas.Children.Add(line);
    }

    private static void AddText(Canvas canvas, string text, double x, double y,
        bool center = false, bool rightAlign = false)
    {
        var tb = new TextBlock { Text = text, Foreground = TextBrush, FontSize = 11 };
        tb.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        double dx = x;
        if (center) dx = x - tb.DesiredSize.Width / 2;
        if (rightAlign) dx = x - tb.DesiredSize.Width;
        Canvas.SetLeft(tb, dx);
        Canvas.SetTop(tb, y);
        canvas.Children.Add(tb);
    }
}
