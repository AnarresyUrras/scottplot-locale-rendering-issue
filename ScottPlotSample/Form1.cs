using ScottPlot;
using ScottPlot.WinForms;

namespace ScottPlotSample
{
    public partial class Form1 : Form
    {
        public class Sales
        {
            public string Category { get; set; }
            public double Amount { get; set; }
        }

        private static int ToInt(byte a, byte r, byte g, byte b)
        {
            return (a << 24) | (r << 16) | (g << 8) | b;
        }

        public static ScottPlot.Color FromRGB(byte r, byte g, byte b)
        {
            int argb = ToInt(255, r, g, b);
            return ScottPlot.Color.FromARGB(argb);
        }

        public static readonly ScottPlot.Color[] Schema =
        {
            FromRGB(233, 72, 88),
            FromRGB(243, 163, 42),
            FromRGB(241, 231, 132),
            FromRGB(130, 191, 110),
            FromRGB(60, 180, 203),
            FromRGB(140, 101, 154),
            FromRGB(25, 71, 110),
            FromRGB(193, 193, 193),
            FromRGB(150, 118, 96),
            FromRGB(25, 25, 25)
        };
        public Form1()
        {
            List<Sales> sales = new List<Sales>
            {
                new() { Category = "Beverage", Amount = 286526 },
                new() { Category = "Dairy Products", Amount = 251330 },
                new() { Category = "Meat / Poultry", Amount = 178188 },
                new() { Category = "Confections", Amount = 177099 },
                new() { Category = "Seafood", Amount = 141623 },
                new() { Category = "Condiments", Amount = 113694 },
                new() { Category = "Produce", Amount = 105268 },
                new() { Category = "Grains / Cereals", Amount = 100726 },

            };            

            InitializeComponent();

            string fontPath = Path.Combine(
                AppContext.BaseDirectory,
                "Fonts",
                "Inter-Regular.ttf"
            );

            ScottPlot.Fonts.AddFontFile("Inter", fontPath);

            var formsPlot = new FormsPlot { Dock = DockStyle.Fill };
            this.Controls.Add(formsPlot);

            List<Bar> bars = new();

            for (int i = 0; i < sales.Count; i++)
            {
                var sale = sales[i];

                ScottPlot.Bar bar = new()
                {
                    Position = i + 1,
                    Value = sale.Amount,
                    Label = sale.Amount.ToString(),
                    FillColor = Schema[i % Schema.Length]
                };

                bars.Add(bar);
            }

            var barPlot = formsPlot.Plot.Add.Bars(bars);
            
            barPlot.ValueLabelStyle.FontName = "Inter";
            barPlot.ValueLabelStyle.FontSize = 12;

            string[] tickLabels = sales.Select(s => s.Category).ToArray();
            formsPlot.Plot.Axes.Left.SetTicks(Enumerable.Range(1, tickLabels.Length).Select(i => (double)i).ToArray(), tickLabels);
            formsPlot.Plot.Axes.Left.TickLabelStyle.FontName = "Inter";
            formsPlot.Plot.Axes.Left.TickLabelStyle.FontSize = 12;
            formsPlot.Plot.Axes.Left.Label.FontName = "Inter";
            formsPlot.Plot.Axes.Left.Label.FontSize = 14;
            var tickGen = new ScottPlot.TickGenerators.NumericFixedInterval(50000)
            {
                LabelFormatter = v => v.ToString() + " €"
            };

            formsPlot.Plot.Axes.Bottom.TickGenerator = tickGen;
            formsPlot.Plot.Axes.Bottom.Label.FontName = "Inter";
            formsPlot.Plot.Axes.Bottom.Label.FontSize = 14;
            formsPlot.Plot.Axes.Bottom.TickLabelStyle.FontName = "Inter";
            formsPlot.Plot.Axes.Bottom.TickLabelStyle.FontSize = 12;

            formsPlot.Plot.Axes.Title.Label.FontName = "Inter";
            formsPlot.Plot.Axes.Title.Label.FontSize = 18;

            barPlot.Horizontal = true;

            formsPlot.Plot.Title("Umsatz nach Kategorien");
            formsPlot.Plot.XLabel("Umsatz");
            formsPlot.Plot.YLabel("Kategorien");

            formsPlot.Plot.Grid.YAxisStyle.IsVisible = false;

            formsPlot.Plot.Axes.Margins(left: 0, right: 0.15);

            string path = Path.Combine(AppContext.BaseDirectory, "barchart.png");

            formsPlot.Plot.SavePng(path, 600, 400);
        }
    }
}
