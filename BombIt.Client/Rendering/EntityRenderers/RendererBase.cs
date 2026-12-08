using System.Windows;
using System.Windows.Controls;

namespace BombIt.Client.Rendering.EntityRenderers;

// Template Method Pattern - pirmoji bazine klase su virtual metodu,
// kad antra klase (EntityRenderer) C# kalboje galetu ji uzrakinti su 'sealed override'
public abstract class RendererBase<TDto>
{
    public virtual void Render(Canvas canvas, ICollection<UIElement> trackedObjects, TDto entity, int tileSize)
    {
    }
}
