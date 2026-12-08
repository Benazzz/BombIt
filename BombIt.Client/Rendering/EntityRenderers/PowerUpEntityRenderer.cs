using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using BombIt.Shared.DTOs;
using BombIt.Shared.Enums;

namespace BombIt.Client.Rendering.EntityRenderers;

// Template Method Pattern - ConcreteClass #3 (sealed, taip pat perraso CreateOverlayVisual kabliuka)
public sealed class PowerUpEntityRenderer : EntityRenderer<PowerUpStateDto>
{
    protected override (double X, double Y) GetPosition(PowerUpStateDto entity) =>
        (entity.X, entity.Y);

    protected override FrameworkElement CreatePrimaryVisual(PowerUpStateDto entity, int tileSize)
    {
        var (color, _) = GetPowerUpVisual(entity.Type);
        return new Rectangle
        {
            Width = tileSize * 0.6,
            Height = tileSize * 0.6,
            Fill = color,
            RadiusX = 4,
            RadiusY = 4
        };
    }

    protected override bool HasOverlay() => true;

    protected override FrameworkElement? CreateOverlayVisual(PowerUpStateDto entity, int tileSize)
    {
        var (_, label) = GetPowerUpVisual(entity.Type);
        return new TextBlock
        {
            Text = label,
            Foreground = Brushes.White,
            FontSize = 10,
            FontWeight = FontWeights.Bold,
            HorizontalAlignment = HorizontalAlignment.Center
        };
    }

    private static (Brush Color, string Label) GetPowerUpVisual(PowerUpType type) =>
        type switch
        {
            PowerUpType.BombUp => (Brushes.Purple, "B+"),
            PowerUpType.FireUp => (Brushes.Red, "F+"),
            PowerUpType.SpeedUp => (Brushes.DeepSkyBlue, "S+"),
            PowerUpType.Invulnerability => (Brushes.Gold, "INV"),
            _ => (Brushes.Magenta, "?")
        };
}
