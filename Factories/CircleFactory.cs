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
    }
}
