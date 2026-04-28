using System;
using System.Collections.Generic;
using System.Text;

namespace lab2.Shapes
{
    /// <summary>
    /// Represents a rectangle using top-left coordinates and size.
    /// </summary>
    public class RectangleShape: IShape
    {
        public string Name => "Rectangle";

        public int X { get; }
        public int Y { get; }
        public int Width { get; }
        public int Height { get; }

        public RectangleShape(int x, int y, int width, int height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

    }
}
