using lab2.Shapes;
using System;
using System.Collections.Generic;
using System.Text;

namespace lab2.Rendering
{
    /// <summary>
    /// Draws rectangle shapes.
    /// </summary>
    public class RectangleRenderer : IShapeRenderer
    {
        public void Draw(Graphics g, IShape shape)
        {
            var rect = (RectangleShape)shape;
            g.DrawRectangle(Pens.Black, rect.X, rect.Y, rect.Width, rect.Height);
        }
    }
}
