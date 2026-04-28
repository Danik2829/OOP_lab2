using System;
using System.Collections.Generic;
using System.Text;

namespace lab2.Shapes
{
    /// <summary>
    /// Represents a line segment using two points.
    /// </summary>
    public class LineShape : IShape
    {
        public string Name => "Line";
        public int X1 { get; }
        public int Y1 { get; }
        public int X2 { get; }
        public int Y2 { get; }
        public LineShape(int x1, int y1, int x2, int y2)
        {
            X1 = x1;
            Y1 = y1;
            X2 = x2;
            Y2 = y2;
        }
    }
}
