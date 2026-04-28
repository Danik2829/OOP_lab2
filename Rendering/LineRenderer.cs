using lab2.Shapes;
using System;
using System.Collections.Generic;
using System.Text;

namespace lab2.Rendering
{
    /// <summary>
    /// Draws line shapes.
    /// </summary>
    public class LineRenderer : IShapeRenderer
    {
        public void Draw(Graphics g, IShape shape)
        {
            var line = (LineShape)shape;
            g.DrawLine(Pens.Black, line.X1, line.Y1, line.X2, line.Y2);
        }
    }
}
