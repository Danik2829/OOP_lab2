using lab2.Factories;
using lab2.Rendering;
using lab2.Shapes;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace lab2.UI
{
    /// <summary>
    /// Main form of the graphic editor.
    /// Provides UI for creating and displaying shapes.
    /// </summary>
    public class MainForm : Form
    {
        private readonly List<IShape> _shapes = new();
        private readonly Dictionary<string, IShapeFactory> _factories = new();
        private readonly RendererRegistry _rendererRegistry = new();

        private ComboBox _shapeComboBox;
        private TextBox _paramsTextBox;
        private Label _hintLabel;
        private Button _addButton;

        public MainForm()
        {
            InitializeFactories();
            InitializeRenderers();
            InitializeUI();
        }

        private void InitializeFactories()
        {
            RegisterFactory(new RectangleFactory());
            RegisterFactory(new CircleFactory());
            RegisterFactory(new LineFactory());
        }

        private void RegisterFactory(IShapeFactory factory)
        {
            _factories[factory.Name] = factory;
        }

        private void InitializeRenderers()
        {
            _rendererRegistry.Register<RectangleShape>(new RectangleRenderer());
            _rendererRegistry.Register<CircleShape>(new CircleRenderer());
            _rendererRegistry.Register<LineShape>(new LineRenderer());
        }

        private void InitializeUI()
        {
            Text = "Primitive Graphic Editor";
            Width = 900;
            Height = 600;
            DoubleBuffered = true;

            _shapeComboBox = new ComboBox
            {
                Left = 10,
                Top = 10,
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            _shapeComboBox.Items.AddRange(_factories.Keys.ToArray());
            _shapeComboBox.SelectedIndexChanged += ShapeComboBox_SelectedIndexChanged;
            _shapeComboBox.SelectedIndex = 0;

            _hintLabel = new Label
            {
                Left = 180,
                Top = 14,
                Width = 300
            };

            _paramsTextBox = new TextBox
            {
                Left = 10,
                Top = 45,
                Width = 300
            };

            _addButton = new Button
            {
                Left = 330,
                Top = 43,
                Width = 100,
                Text = "Add"
            };

            _addButton.Click += AddButton_Click;

            Controls.Add(_shapeComboBox);
            Controls.Add(_hintLabel);
            Controls.Add(_paramsTextBox);
            Controls.Add(_addButton);

            UpdateHint();
        }

        private void ShapeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateHint();
        }

        private void UpdateHint()
        {
            string selected = _shapeComboBox.SelectedItem.ToString();
            _hintLabel.Text = $"Params: {_factories[selected].ParametersHint}";
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            string selected = _shapeComboBox.SelectedItem.ToString();
            var factory = _factories[selected];

            var parts = _paramsTextBox.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != factory.RequiredParametersCount)
            {
                MessageBox.Show($"Expected {factory.RequiredParametersCount} values.");
                return;
            }

            try
            {
                int[] values = parts.Select(int.Parse).ToArray();
                IShape shape = factory.Create(values);

                _shapes.Add(shape);
                Invalidate();
            }
            catch
            {
                MessageBox.Show("Invalid input format. Use integers separated by spaces.");
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            foreach (var shape in _shapes)
            {
                var renderer = _rendererRegistry.GetRenderer(shape);
                renderer.Draw(e.Graphics, shape);
            }
        }
    }
}