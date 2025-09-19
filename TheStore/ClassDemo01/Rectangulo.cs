namespace ClassDemo01
{
    internal partial class Program
    {
        class Rectangulo
        {
            // campos:
            double baseRectangulo;
            double alturaRectangulo;
            string colorRectangulo;

            public Rectangulo()
            {
                baseRectangulo = 15;
                alturaRectangulo = 3;
                colorRectangulo = "Negro";
            }

            // Sobrecarga:
            public Rectangulo(double baseRectanguloInicial,
                double alturaRectanguloInicial)
            {
                baseRectangulo = baseRectanguloInicial;
                alturaRectangulo = alturaRectanguloInicial;
            }

            // métodos:
            public double CalcularArea()
            {
                return alturaRectangulo * baseRectangulo;
            }
            public double CalcularPerimetro()
            {
                return 2 * (alturaRectangulo + baseRectangulo);
            }

            // Método estático
            public static double CalcularPerimetroRectangulo(double alturaRectangulo, double baseRectangulo)
            {
                return (2 * alturaRectangulo) + (2 * baseRectangulo);
            }

            // Deconstructor
            public void Deconstruct(out double baseRect, out double alturaRect)
            {
                baseRect = baseRectangulo;
                alturaRect = alturaRectangulo;
            }
        }
    }
}
