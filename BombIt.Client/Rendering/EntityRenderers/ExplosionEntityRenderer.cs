using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using BombIt.Shared.DTOs;

namespace BombIt.Client.Rendering.EntityRenderers;

// Template Method Pattern - ConcreteClass #2 (sealed)
public sealed class ExplosionEntityRenderer : EntityRenderer<ExplosionStateDto>
{
    protected override (double X, double Y) GetPosition(ExplosionStateDto entity) =>
        (entity.X, entity.Y);

    protected override FrameworkElement CreatePrimaryVisual(ExplosionStateDto entity, int tileSize) =>
        new Rectangle
        {
            Width = tileSize,
            Height = tileSize,
            Fill = Brushes.OrangeRed,
            Opacity = 0.8
        };
}
