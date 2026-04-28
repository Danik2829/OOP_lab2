using lab2.Shapes;
using System;
using System.Collections.Generic;
using System.Text;

namespace lab2.Rendering
{
    /// <summary>
    /// Draws circle shapes.
    /// </summary>
    public class CircleRenderer : IShapeRenderer
    {
        public void Draw(Graphics g, IShape shape)
        {
            var circle = (CircleShape)shape;

            int x = circle.CenterX - circle.Radius;
            int y = circle.CenterY - circle.Radius;
            int d = circle.Radius * 2;

            g.DrawEllipse(Pens.Black, x, y, d, d);
        }
    }
}
