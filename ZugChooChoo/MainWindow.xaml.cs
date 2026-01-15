using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using System.Windows;

namespace ZugChooChoo;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly TextBlock[,] _cells = new TextBlock[9, 4];

    private readonly DispatcherTimer _refreshTimer;

    private double items;
    private double minutes;
    private double stackSize;
    
    public MainWindow()
    {
        InitializeComponent();
        BuildTable();

        _refreshTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(150)
        };
        _refreshTimer.Tick += (_, __) =>
        {
            _refreshTimer.Stop();
            RefreshOutput();
        };

        RefreshOutput();
    }
    
    private void BuildTable()
    {
        OutputGrid.Children.Clear();

        for (int r = 0; r < 9; r++)
        {
            for (int c = 0; c < 4; c++)
            {
                var tb = new TextBlock
                {
                    Text = "",
                    TextAlignment = TextAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };

                var cell = new Border
                {
                    BorderBrush = Brushes.LightGray,
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(6),
                    Background = Brushes.White,
                    Child = tb
                };

                _cells[r, c] = tb;
                OutputGrid.Children.Add(cell);
            }
        }
    }

    private void AnyInput_TextChanged(object sender, TextChangedEventArgs e)
    {
        _refreshTimer.Stop();
        _refreshTimer.Start();
    }
    
    private bool TryReadDouble(TextBox tb, out double value)
    {
        var s = (tb.Text ?? "").Trim();

        // Accept both comma and dot as decimal separator
        s = s.Replace(',', '.');

        return double.TryParse(
            s,
            NumberStyles.Float | NumberStyles.AllowThousands,
            CultureInfo.InvariantCulture,
            out value);
    }

    private void RefreshOutput()
    {
        bool ok1 = TryReadDouble(Input1TextBox, out double items);
        bool ok2 = TryReadDouble(Input2TextBox, out double minutes);
        bool ok3 = TryReadDouble(Input3TextBox, out double stackSize);

        if (!ok1 || !ok2 || !ok3)
        {
            // Example: show "invalid" when any input is not a number
            for (int r = 0; r < 9; r++)
            for (int c = 0; c < 4; c++)
            {
                if (r == 0)
                {
                    switch (c)
                    {
                        case 0:
                            _cells[r, c].Text = "Wagen pro Zug";
                            break;
                        case 1:
                            _cells[r, c].Text = "Kapazität pro Zug";
                            break;
                        case 2:
                            _cells[r, c].Text = "benötigte Züge";
                            break;
                        case 3:
                            _cells[r, c].Text = "Effizienz";
                            break;
                    }
                }
                else
                    _cells[r, c].Text = "";
            }
            return;
        }

        for (int r = 1; r < 9; r++)
        {
            for (int c = 0; c < 4; c++)
            {
                switch (c)
                {
                    case 0:
                        _cells[r, c].Text = $"{r}";
                        break;
                    case 1:
                        _cells[r, c].Text = $"{r * 32 * stackSize}";
                        break;
                    case 2:
                        _cells[r, c].Text = $"{Math.Ceiling((items * minutes) / (r * 32 * stackSize))}";
                        break;
                    case 3:
                        _cells[r, c].Text = $"{Math.Round((r * 32 * stackSize * 100) / (items * minutes), 2) * Math.Ceiling((items * minutes) / (r * 32 * stackSize))}%";
                        break;
                }
            }
        }
    }
}