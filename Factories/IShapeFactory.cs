using lab2.Shapes;
using System;
using System.Collections.Generic;
using System.Text;

namespace lab2.Factories
{
    /// <summary>
    /// Factory interface for creating shapes from user input.
    /// </summary>
    public interface IShapeFactory
    {
        string Name { get; }

        IShape Create(params int[] values);
        int RequiredParametersCount { get; }
        string ParametersHint { get; }
    }
}
