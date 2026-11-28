namespace OperacionesBasicas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Suma suma = new Suma();
            decimal primerValor = 5;
            decimal segundoValor = 3;
            MostrarResultado(primerValor, segundoValor, suma);

            Resta resta = new Resta();
            MostrarResultado(primerValor, segundoValor, resta);

            Multiplicacion multiplicacion = new Multiplicacion();
            MostrarResultado(primerValor, segundoValor, multiplicacion);

            Division division = new Division();
            MostrarResultado(primerValor, segundoValor, division);

        }

        static void MostrarResultado(decimal a, decimal b, OBAbstracta operacion)
        {
            Console.WriteLine(operacion.Calcular(a, b));
        }
    }
}
