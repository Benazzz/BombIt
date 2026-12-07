using System.Windows;
using System.Windows.Controls;

namespace BombIt.Client.Rendering.EntityRenderers;

// Template Method Pattern - AbstractClass: apibrezia bendra WPF objekto piesimo algoritma
public abstract class EntityRenderer<TDto>
{
    public void RenderAll(Canvas canvas, ICollection<UIElement> trackedObjects, IEnumerable<TDto> entities, int tileSize)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(trackedObjects);
        ArgumentNullException.ThrowIfNull(entities);

        foreach (var entity in entities)
        {
            Render(canvas, trackedObjects, entity, tileSize);
        }
    }

    // Template Method - nevirtualus (final) skeletas, nustatantis griezta zingsniu tvarka
    public void Render(Canvas canvas, ICollection<UIElement> trackedObjects, TDto entity, int tileSize)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(trackedObjects);

        var (x, y) = GetPosition(entity);

        FrameworkElement primary = CreatePrimaryVisual(entity, tileSize);
        PlaceCentered(canvas, trackedObjects, primary, x, y, tileSize);

        FrameworkElement? overlay = CreateOverlayVisual(entity, tileSize);
        if (overlay is not null)
        {
            PlaceCentered(canvas, trackedObjects, overlay, x, y, tileSize);
        }
    }

    // Abstraktus zingsniai, kuriuos privalo realizuoti konkrecios (sealed) klases
    protected abstract (double X, double Y) GetPosition(TDto entity);
    protected abstract FrameworkElement CreatePrimaryVisual(TDto entity, int tileSize);

    // Hook (kabliukas) - neprivalomas papildomas sluoksnis (pvz., tekstinis uzrasas)
    protected virtual FrameworkElement? CreateOverlayVisual(TDto entity, int tileSize) => null;

    private static void PlaceCentered(
        Canvas canvas,
        ICollection<UIElement> trackedObjects,
        FrameworkElement element,
        double x,
        double y,
        int tileSize)
    {
        if (double.IsNaN(element.Width) || double.IsNaN(element.Height))
        {
            element.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        }

        double width = double.IsNaN(element.Width) ? element.DesiredSize.Width : element.Width;
        double height = double.IsNaN(element.Height) ? element.DesiredSize.Height : element.Height;

        Canvas.SetLeft(element, x * tileSize - width / 2);
        Canvas.SetTop(element, y * tileSize - height / 2);

        canvas.Children.Add(element);
        trackedObjects.Add(element);
    }
}
