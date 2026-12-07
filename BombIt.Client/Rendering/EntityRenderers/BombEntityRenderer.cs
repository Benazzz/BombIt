using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using BombIt.Shared.DTOs;

namespace BombIt.Client.Rendering.EntityRenderers;

// Template Method Pattern - ConcreteClass #1 (sealed)
public sealed class BombEntityRenderer : EntityRenderer<BombStateDto>
{
    private readonly BitmapImage _bombImage = new(new Uri("pack://application:,,,/Assets/bomb.png"));

    protected override (double X, double Y) GetPosition(BombStateDto entity) =>
        (entity.X, entity.Y);

    protected override FrameworkElement CreatePrimaryVisual(BombStateDto entity, int tileSize) =>
        new Image
        {
            Source = _bombImage,
            Width = tileSize * 0.8,
            Height = tileSize * 0.8
        };
}
