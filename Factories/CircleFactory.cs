using lab2.Shapes;
using System;
using System.Collections.Generic;
using System.Text;

namespace lab2.Factories
{
    /// <summary>
    /// Factory for creating circle shapes.
    /// </summary>
    public class CircleFactory : IShapeFactory
    {
        public string Name => "Circle";
        public int RequiredParametersCount => 3;
        public string ParametersHint => "CenterX CenterY Radius";

        public IShape Create(params int[] values)
        {
            return new CircleShape(values[0], values[1], values[2]);
        }

        public IShape CreateFromMouse(Point start, Point end)
        {
            int left = Math.Min(start.X, end.X);
            int top = Math.Min(start.Y, end.Y);
            int width = Math.Abs(end.X - start.X);
            int height = Math.Abs(end.Y - start.Y);

            int radius = Math.Min(width, height) / 2;

            return new CircleShape(left + radius, top + radius, radius);
        }
    }
}
