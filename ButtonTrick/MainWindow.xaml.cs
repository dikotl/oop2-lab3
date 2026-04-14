using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ButtonTrick;

public partial class MainWindow : Window
{
    private const double ESCAPE_THRESHOLD = 20.0;
    private bool _isNoButtonMoved = false;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void Window_Loaded(object? sender, RoutedEventArgs e)
    {
        // UpdateLayout ensures ActualWidth and ActualHeight are calculated before positioning.
        UpdateLayout();
        SetElementsPosition();
    }

    private void Window_SizeChanged(object? sender, SizeChangedEventArgs e)
    {
        SetElementsPosition();
    }

    private void SetElementsPosition()
    {
        // Position TextBlock at top center.
        Canvas.SetTop(HeaderTextBlock, 20);
        Canvas.SetLeft(HeaderTextBlock, (MainCanvas.ActualWidth - HeaderTextBlock.ActualWidth) / 2);

        // Position "Yes" Button at center-left.
        Canvas.SetTop(YesButton, (MainCanvas.ActualHeight - YesButton.ActualHeight) / 2);
        Canvas.SetLeft(YesButton, (MainCanvas.ActualWidth / 4) - (YesButton.ActualWidth / 2));

        // Position "No" Button at center-right.
        if (!_isNoButtonMoved)
        {
            Canvas.SetTop(NoButton, (MainCanvas.ActualHeight - NoButton.ActualHeight) / 2);
            Canvas.SetLeft(NoButton, (MainCanvas.ActualWidth / 4) * 3 - (NoButton.ActualWidth / 2));
        }
        else
        {
            EnsureNoButtonInBounds();
        }
    }

    private void MainCanvas_MouseMove(object? sender, MouseEventArgs mouse)
    {
        var x = Canvas.GetLeft(NoButton);
        var y = Canvas.GetTop(NoButton);

        if (double.IsNaN(x)) x = 0;
        if (double.IsNaN(y)) y = 0;

        var buttonRect = new Rect(x, y, NoButton.ActualWidth, NoButton.ActualHeight);
        buttonRect.Inflate(ESCAPE_THRESHOLD, ESCAPE_THRESHOLD);

        if (buttonRect.Contains(mouse.GetPosition(MainCanvas)))
        {
            RunAway();
        }
    }

    private void RunAway()
    {
        _isNoButtonMoved = true;

        var maxX = Math.Max(0, MainCanvas.ActualWidth - NoButton.ActualWidth);
        var maxY = Math.Max(0, MainCanvas.ActualHeight - NoButton.ActualHeight);

        var yesButtonRect = new Rect(
            x: Canvas.GetLeft(YesButton),
            y: Canvas.GetTop(YesButton),
            width: YesButton.ActualWidth,
            height: YesButton.ActualHeight
        );
        var textRect = new Rect(
            x: Canvas.GetLeft(HeaderTextBlock),
            y: Canvas.GetTop(HeaderTextBlock),
            width: HeaderTextBlock.ActualWidth,
            height: HeaderTextBlock.ActualHeight
        );

        // Add some padding so the "No" button doesn't touch them.
        yesButtonRect.Inflate(10, 10);
        textRect.Inflate(10, 10);

        int attempts = 0;
        double x, y;
        Rect pos, mouseRect; // C# sucks.

        do
        {
            x = Random.Shared.NextDouble() * maxX;
            y = Random.Shared.NextDouble() * maxY;
            pos = new Rect(x, y, NoButton.ActualWidth, NoButton.ActualHeight);

            // Ensure the new spot isn't right on top of the user's cursor.
            var mousePos = Mouse.GetPosition(MainCanvas);
            mouseRect = new Rect(mousePos.X - 40, mousePos.Y - 40, 80, 80);

            ++attempts;
        }
        while (attempts < 100 &&
           (pos.IntersectsWith(yesButtonRect) ||
            pos.IntersectsWith(textRect) ||
            pos.IntersectsWith(mouseRect)));

        Canvas.SetLeft(NoButton, x);
        Canvas.SetTop(NoButton, y);
    }

    private void EnsureNoButtonInBounds()
    {
        var x = Canvas.GetLeft(NoButton);
        var y = Canvas.GetTop(NoButton);

        if (x > MainCanvas.ActualWidth - NoButton.ActualWidth)
        {
            Canvas.SetLeft(NoButton, MainCanvas.ActualWidth - NoButton.ActualWidth);
        }
        if (y > MainCanvas.ActualHeight - NoButton.ActualHeight)
        {
            Canvas.SetTop(NoButton, MainCanvas.ActualHeight - NoButton.ActualHeight);
        }
    }

    private void NoButton_Click(object? sender, RoutedEventArgs e)
    {
        MessageBox.Show("HOW???", "Impossible", MessageBoxButton.OK, MessageBoxImage.Exclamation);
    }

    private void YesButton_Click(object? sender, RoutedEventArgs e)
    {
        MessageBox.Show("Great choice!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
