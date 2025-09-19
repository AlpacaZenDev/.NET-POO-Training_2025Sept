namespace ClassDemo01
{
    internal partial class Program
    {

        static void Main(string[] args)
        {
            // Instancias de la clase rectángulo u objetos
            Rectangulo rectangulo = new Rectangulo(23,50);
            double resultadoArea = rectangulo.CalcularPerimetro();
            double resultadoPerimetro = rectangulo.CalcularArea();
            double resultadoPerimetro2 = Rectangulo.CalcularPerimetroRectangulo(23, 24); // En este caso, llama directamente a la clase y no al método

            Rectangulo rectangulo2 = new Rectangulo();
            Rectangulo cuadrado = new Rectangulo();

            (var baseRect, var alturaRect) = rectangulo;

            //Console.WriteLine(baseRect);
            //Console.WriteLine(alturaRect);

            Circulo circulo1 = new Circulo(20);
            Circulo circulo2 = new Circulo(50);
            Circulo circulo3 = new Circulo(10);

            Console.WriteLine(Circulo.numeroDeCirculos);

            Console.ReadLine();

        }

    }
}
