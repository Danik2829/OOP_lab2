using lab2.Factories;
using lab2.Rendering;
using lab2.Shapes;

namespace lab2
{
    public partial class Form1 : Form
    {
        private readonly List<IShape> _shapes = new();
        private readonly Dictionary<string, IShapeFactory> _factories = new();
        private readonly RendererRegistry _rendererRegistry = new();

        private ComboBox _shapeComboBox;
        private TextBox _paramsTextBox;
        private Label _hintLabel;
        private Button _addButton;
        private Button _clearButton;

        private bool _isDrawing = false;
        private Point _startPoint;
        private Point _currentPoint;
        private IShape? _previewShape;

        public Form1()
        {
            InitializeComponent();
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

            if (_shapeComboBox.Items.Count > 0)
                _shapeComboBox.SelectedIndex = 0;

            _shapeComboBox.SelectedIndexChanged += ShapeComboBox_SelectedIndexChanged;

            _hintLabel = new Label
            {
                Left = 180,
                Top = 14,
                Width = 400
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

            _clearButton = new Button
            {
                Left = 440,
                Top = 43,
                Width = 100,
                Text = "Clear"
            };

            _clearButton.Click += ClearButton_Click;

            Controls.Add(_shapeComboBox);
            Controls.Add(_hintLabel);
            Controls.Add(_paramsTextBox);
            Controls.Add(_addButton);
            Controls.Add(_clearButton);

            UpdateHint();

            MouseDown += Form1_MouseDown;
            MouseMove += Form1_MouseMove;
            MouseUp += Form1_MouseUp;
        }

        private void ShapeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateHint();
        }

        private void UpdateHint()
        {
            if (_shapeComboBox.SelectedItem == null)
                return;

            string selected = _shapeComboBox.SelectedItem.ToString();

            if (!_factories.TryGetValue(selected, out var factory))
                return;

            _hintLabel.Text = $"Params: {factory.ParametersHint}";
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (_shapeComboBox.SelectedItem == null)
                return;

            string selected = _shapeComboBox.SelectedItem.ToString();

            if (!_factories.TryGetValue(selected, out var factory))
                return;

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

        private void ClearButton_Click(object sender, EventArgs e)
        {
            _shapes.Clear();
            _previewShape = null;
            Invalidate();
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            if (e.Y < 80)
                return;

            _isDrawing = true;
            _startPoint = e.Location;
            _currentPoint = e.Location;
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_isDrawing)
                return;

            _currentPoint = e.Location;
            _previewShape = CreateShapeFromMouse(_startPoint, _currentPoint);

            Invalidate();
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (!_isDrawing)
                return;

            _isDrawing = false;
            _currentPoint = e.Location;

            var shape = CreateShapeFromMouse(_startPoint, _currentPoint);

            if (shape != null)
                _shapes.Add(shape);

            _previewShape = null;
            Invalidate();
        }

        private IShape? CreateShapeFromMouse(Point start, Point end)
        {
            if (_shapeComboBox.SelectedItem == null)
                return null;

            string selected = _shapeComboBox.SelectedItem.ToString();

            if (!_factories.TryGetValue(selected, out var factory))
                return null;

            return factory.CreateFromMouse(start, end);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            foreach (var shape in _shapes)
            {
                var renderer = _rendererRegistry.GetRenderer(shape);
                renderer.Draw(e.Graphics, shape);
            }

            if (_previewShape != null)
            {
                var renderer = _rendererRegistry.GetRenderer(_previewShape);
                renderer.Draw(e.Graphics, _previewShape);
            }
        }
    }
}