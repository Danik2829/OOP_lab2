using lab2.Shapes;
using System;
using System.Collections.Generic;
using System.Text;

namespace lab2.Rendering
{
    /// <summary>
    /// Renderer interface for drawing shapes.
    /// Shapes do not know how to draw themselves.
    /// </summary>
    public interface IShapeRenderer
    {
        void Draw(Graphics g, IShape shape);
    }
}
