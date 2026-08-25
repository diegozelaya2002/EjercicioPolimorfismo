Circulo circulo = new Circulo();
circulo.Nombre = "Circulo";
circulo.Radio = 5;

Rectangulo rectangulo = new Rectangulo();
rectangulo.Nombre = "Rectángulo";
rectangulo.Ancho = 10;
rectangulo.Alto = 4;

List<Forma> formas = new List<Forma>();
formas.Add(circulo);
formas.Add(rectangulo);

foreach (Forma forma in formas)
{
    Console.WriteLine($"Nombre: {forma.Nombre}");
    Console.WriteLine($"Area: {forma.CalcularArea():F2}");
    Console.WriteLine();
}