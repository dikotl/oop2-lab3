using System.Windows;
using System.Windows.Controls;

namespace ButtonGenerator;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Generate_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(txtFrom.Text, out int fromVal))
        {
            InvalidInput("from");
            return;
        }
        if (!int.TryParse(txtTo.Text, out int toVal))
        {
            InvalidInput("to");
            return;
        }
        if (!int.TryParse(txtStep.Text, out int stepVal))
        {
            InvalidInput("step");
            return;
        }
        if (stepVal == 0)
        {
            Warning("Step cannot be zero.");
            return;
        }

        // Clear previous buttons.
        btnContainer.Children.Clear();

        if (stepVal > 0)
        {
            for (int i = fromVal; i <= toVal; i += stepVal)
            {
                CreateAndAddButton(i);
            }
        }
        else
        {
            for (int i = fromVal; i >= toVal; i += stepVal)
            {
                CreateAndAddButton(i);
            }
        }
    }

    private void CreateAndAddButton(int value)
    {
        var button = new Button
        {
            Content = $"{value}",
            Width = 50,
            Height = 30,
            Margin = new Thickness(5),
        };

        var clickCount = 0;
        var lowestDivisor = 0;

        button.Click += (_, _) =>
        {
            if (clickCount == 0)
            {
                lowestDivisor = GetLowestDivisor(value);
            }

            ++clickCount;

            var message = (lowestDivisor == value && Math.Abs(value) > 1)
                        ? $"{value} is a prime number."
                        : $"The lowest divisor for {value} is {lowestDivisor}.";

            if (Math.Abs(value) <= 1)
            {
                message = $"{value} does not have a valid lowest divisor greater than 1.";
            }

            if (clickCount > 1)
            {
                message += $"\n\nYou have clicked this button {clickCount} times.";
            }

            MessageBox.Show(message,
                            $"Button {value} Information",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
        };
        btnContainer.Children.Add(button);
    }

    private void Remove_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(txtDivisible.Text, out int divisor) || divisor == 0)
        {
            InvalidInput("divisible to");
            return;
        }

        for (int i = btnContainer.Children.Count - 1; i >= 0; i--)
        {
            if (btnContainer.Children[i] is Button button &&
                int.TryParse(button.Content.ToString(), out int value))
            {
                if (value % divisor == 0)
                {
                    btnContainer.Children.RemoveAt(i);
                }
            }
        }
    }

    private static int GetLowestDivisor(int n)
    {
        n = Math.Abs(n);

        if (n > 1)
        {
            for (int i = 2; i <= Math.Sqrt(n); i++)
            {
                if (n % i == 0)
                {
                    return i;
                }
            }
        }

        return n;
    }

    private static void InvalidInput(string textField)
    {
        Warning($"Please enter valid integer value in '{textField}' field.");
    }

    private static void Warning(string message)
    {
        MessageBox.Show(message, "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}
