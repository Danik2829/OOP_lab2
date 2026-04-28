using lab2.Shapes;
using System;
using System.Collections.Generic;
using System.Text;

namespace lab2.Factories
{
    /// <summary>
    /// Factory for creating rectangle shapes.
    /// </summary>
    public class RectangleFactory : IShapeFactory
    {
        public string Name => "Rectangle";
        public int RequiredParametersCount => 4;
        public string ParametersHint => "X Y Width Height";

        public IShape Create(params int[] values)
        {
            return new RectangleShape(values[0], values[1], values[2], values[3]);
        }

        public IShape CreateFromMouse(Point start, Point end)
        {
            int left = Math.Min(start.X, end.X);
            int top = Math.Min(start.Y, end.Y);
            int width = Math.Abs(end.X - start.X);
            int height = Math.Abs(end.Y - start.Y);

            return new RectangleShape(left, top, width, height);
        }
    }
}
