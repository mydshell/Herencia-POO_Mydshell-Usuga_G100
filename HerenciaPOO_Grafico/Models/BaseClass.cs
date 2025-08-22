using System;

namespace HerenciaPOO_Grafico.Models
{
    // CLASE PADRE
    public abstract class Figura
    {
        public double PosicionX { get; set; }
        public double PosicionY { get; set; }

        public Figura(double x, double y)
        {
            PosicionX = x;
            PosicionY = y;
        }

        public abstract double CalcularArea();
        public abstract double CalcularPerimetro();
    }

    // CLASES HIJAS
    // Cada clase hija hereda de Figura y debe implementar los métodos abstractos
    // Además, cada figura tiene sus propias propiedades específicas
    // como Radio para Círculo, Ancho y Alto para Rectángulo,
    // y LadoA, LadoB, LadoC para Triángulo.
    public class Circulo : Figura
    {
        public double Radio { get; set; }

        public Circulo(double x, double y, double radio) : base(x, y)
        {
            Radio = radio;
        }

        public override double CalcularArea()
        {
            return Math.PI * Radio * Radio;
        }

        public override double CalcularPerimetro()
        {
            return 2 * Math.PI * Radio;
        }
    }

    public class Rectangulo : Figura
    {
        public double Ancho { get; set; }
        public double Alto { get; set; }

        public Rectangulo(double x, double y, double ancho, double alto) : base(x, y)
        {
            Ancho = ancho;
            Alto = alto;
        }

        public override double CalcularArea()
        {
            return Ancho * Alto;
        }

        public override double CalcularPerimetro()
        {
            return 2 * (Ancho + Alto);
        }
    }

    public class Triangulo : Figura
    {
        public double LadoA { get; set; }
        public double LadoB { get; set; }
        public double LadoC { get; set; }

        public Triangulo(double x, double y, double ladoA, double ladoB, double ladoC) : base(x, y)
        {
            LadoA = ladoA;
            LadoB = ladoB;
            LadoC = ladoC;
        }

        public override double CalcularArea()
        {
            double s = (LadoA + LadoB + LadoC) / 2;
            return Math.Sqrt(s * (s - LadoA) * (s - LadoB) * (s - LadoC));
        }

        public override double CalcularPerimetro()
        {
            return LadoA + LadoB + LadoC;
        }
    }
}
