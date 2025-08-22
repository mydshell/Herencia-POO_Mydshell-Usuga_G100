#nullable enable
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Avalonia;
using Avalonia.Interactivity;
using Avalonia.Input;
using System;
using HerenciaPOO_Grafico.Models;

namespace HerenciaPOO_Grafico;

public partial class MainWindow : Window
{
    private TextBox[] inputBoxes = Array.Empty<TextBox>();

    public MainWindow()
    {
        InitializeComponent();
        FiguraCombo.SelectionChanged += FiguraCombo_SelectionChanged;
        CalcularBtn.Click += CalcularBtn_Click;
        MostrarInputs(0);
    }

    private void FiguraCombo_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        MostrarInputs(FiguraCombo.SelectedIndex);
    }

    private void MostrarInputs(int figuraIndex)
    {
        InputsPanel.Children.Clear();
        switch (figuraIndex)
        {
            case 0: // Círculo
                inputBoxes = new TextBox[] {
                    CrearInput("Posición X"),
                    CrearInput("Posición Y"),
                    CrearInput("Radio")
                };
                break;
            case 1: // Rectángulo
                inputBoxes = new TextBox[] {
                    CrearInput("Posición X"),
                    CrearInput("Posición Y"),
                    CrearInput("Ancho"),
                    CrearInput("Alto")
                };
                break;
            case 2: // Triángulo
                inputBoxes = new TextBox[] {
                    CrearInput("Posición X"),
                    CrearInput("Posición Y"),
                    CrearInput("Lado A"),
                    CrearInput("Lado B"),
                    CrearInput("Lado C")
                };
                break;
        }
        foreach (var box in inputBoxes)
            InputsPanel.Children.Add(box);
    }

    private TextBox CrearInput(string placeholder)
    {
        var textBox = new TextBox { Watermark = placeholder, Width = 200, Margin = new Thickness(0, 5, 0, 0) };
        textBox.KeyDown += (s, e) =>
        {
            if (e.Key == Avalonia.Input.Key.Enter)
            {
                var currentIndex = Array.IndexOf(inputBoxes, s as TextBox);
                if (currentIndex < inputBoxes.Length - 1)
                {
                    // Si no es el último input, pasa al siguiente
                    inputBoxes[currentIndex + 1].Focus();
                }
                else
                {
                    // Si es el último input, ejecuta el cálculo
                    CalcularBtn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                }
            }
        };
        return textBox;
    }

    private void CalcularBtn_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            Figura? figura = null;
            int idx = FiguraCombo.SelectedIndex;
            double x = double.Parse(inputBoxes[0].Text ?? "0");
            double y = double.Parse(inputBoxes[1].Text ?? "0");
            if (idx == 0)
            {
                double radio = double.Parse(inputBoxes[2].Text ?? "0");
                figura = new Circulo(x, y, radio);
            }
            else if (idx == 1)
            {
                double ancho = double.Parse(inputBoxes[2].Text ?? "0");
                double alto = double.Parse(inputBoxes[3].Text ?? "0");
                figura = new Rectangulo(x, y, ancho, alto);
            }
            else if (idx == 2)
            {
                double ladoA = double.Parse(inputBoxes[2].Text ?? "0");
                double ladoB = double.Parse(inputBoxes[3].Text ?? "0");
                double ladoC = double.Parse(inputBoxes[4].Text ?? "0");
                figura = new Triangulo(x, y, ladoA, ladoB, ladoC);
            }
            ResultadosTxt.Text = $"Área: {figura?.CalcularArea():F2}\nPerímetro: {figura?.CalcularPerimetro():F2}";
            DibujarFigura(figura);
        }
        catch
        {
            ResultadosTxt.Text = "Datos inválidos";
        }
    }

    private void DibujarFigura(Figura? figura)
    {
        DibujoCanvas.Children.Clear();
        if (figura is Circulo c)
        {
            var ellipse = new Ellipse
            {
                Width = c.Radio * 2,
                Height = c.Radio * 2,
                Stroke = Brushes.Blue,
                StrokeThickness = 2
            };
            Canvas.SetLeft(ellipse, c.PosicionX);
            Canvas.SetTop(ellipse, c.PosicionY);
            DibujoCanvas.Children.Add(ellipse);
        }
        else if (figura is Rectangulo r)
        {
            var rect = new Rectangle
            {
                Width = r.Ancho,
                Height = r.Alto,
                Stroke = Brushes.Green,
                StrokeThickness = 2
            };
            Canvas.SetLeft(rect, r.PosicionX);
            Canvas.SetTop(rect, r.PosicionY);
            DibujoCanvas.Children.Add(rect);
        }
        else if (figura is Triangulo t)
        {
            var poly = new Polygon
            {
                Points = new Points
                {
                    new Point(t.PosicionX, t.PosicionY),
                    new Point(t.PosicionX + t.LadoA, t.PosicionY),
                    new Point(t.PosicionX + t.LadoB, t.PosicionY + t.LadoC)
                },
                Stroke = Brushes.Red,
                StrokeThickness = 2
            };
            DibujoCanvas.Children.Add(poly);
        }
    }
}