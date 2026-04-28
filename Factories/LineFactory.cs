using lab2.Shapes;
using System;
using System.Collections.Generic;
using System.Text;

namespace lab2.Factories
{
    /// <summary>
    /// Factory for creating line shapes.
    /// </summary>
    public class LineFactory : IShapeFactory
    {
        public string Name => "Line";
        public int RequiredParametersCount => 4;
        public string ParametersHint => "X1 Y1 X2 Y2";

        public IShape Create(params int[] values)
        {
            return new LineShape(values[0], values[1], values[2], values[3]);
        }

        public IShape CreateFromMouse(Point start, Point end)
        {
            return new LineShape(start.X, start.Y, end.X, end.Y);
        }
    }
}
