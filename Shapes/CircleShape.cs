using System;
using System.Collections.Generic;
using System.Text;

namespace lab2.Shapes
{
    /// <summary>
    /// Represents a circle using center coordinates and radius.
    /// </summary>
    public class CircleShape : IShape
    {
        public string Name => "Circle";
        public int CenterX { get; }
        public int CenterY { get; }
        public int Radius { get; }

        public CircleShape(int centerX, int centerY, int radius)
        {
            CenterX = centerX;
            CenterY = centerY;
            Radius = radius;
        }
    }
}
