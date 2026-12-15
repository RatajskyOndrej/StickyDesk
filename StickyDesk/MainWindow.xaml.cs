using System;
using System.Windows;
using System.Windows.Input;

namespace StickyDesk;

public partial class MainWindow : Window
{
    // Informace o přesouvání okna
    private bool _isDragging;
    private Point _dragStart;

    public MainWindow()
    {
        InitializeComponent();
    }

    // Začátek přesouvání lístečku
    private void Header_MouseLeftButtonDown(
        object sender, MouseButtonEventArgs e)
    {
        _dragStart = e.GetPosition(this);
        _isDragging = ((UIElement)sender).CaptureMouse();
    }

    // Přesouvání lístečku
    private void Header_MouseMove(
        object sender, MouseEventArgs e)
    {
        if (!_isDragging)
            return;

        if (e.LeftButton != MouseButtonState.Pressed)
        {
            _isDragging = false;
            ((UIElement)sender).ReleaseMouseCapture();
            return;
        }

        Point position = e.GetPosition(this);

        // Výpočet nové pozice
        double newLeft = Left + position.X - _dragStart.X;
        double newTop = Top + position.Y - _dragStart.Y;

        // Dostupná plocha bez hlavního panelu Windows
        Rect workArea = SystemParameters.WorkArea;

        // Maximální povolená pozice
        double maxLeft = Math.Max(
            workArea.Left, workArea.Right - ActualWidth);

        double maxTop = Math.Max(
            workArea.Top, workArea.Bottom - ActualHeight);

        // Omezení pohybu v hranicích obrazovky
        Left = Math.Clamp(newLeft, workArea.Left, maxLeft);
        Top = Math.Clamp(newTop, workArea.Top, maxTop);
    }

    // Ukončení přesouvání
    private void Header_MouseLeftButtonUp(
        object sender, MouseButtonEventArgs e)
    {
        _isDragging = false;
        ((UIElement)sender).ReleaseMouseCapture();
    }

    // Přerušení přesouvání
    private void Header_LostMouseCapture(
        object sender, MouseEventArgs e)
    {
        _isDragging = false;
    }

    // Připnutí nad ostatní aplikace
    private void PinButton_Click(
        object sender, RoutedEventArgs e)
    {
        Topmost = !Topmost;

        PinButton.Content = Topmost
            ? "Odepnout"
            : "Připnout";
    }

    // Zavření lístečku
    private void CloseButton_Click(
        object sender, RoutedEventArgs e)
    {
        Close();
    }
}