using lab2.Shapes;
using System;
using System.Collections.Generic;
using System.Text;

namespace lab2.Rendering
{
    /// <summary>
    /// Stores mapping between shape types and their renderers.
    /// Allows adding new shapes without modifying existing code.
    /// </summary>
    public class RendererRegistry
    {
        private readonly Dictionary<Type, IShapeRenderer> _renderers = new();

        public void Register<TShape>(IShapeRenderer renderer) where TShape : IShape
        {
            _renderers[typeof(TShape)] = renderer;
        }

        public IShapeRenderer GetRenderer(IShape shape)
        {
            return _renderers[shape.GetType()];
        }
    }
}
