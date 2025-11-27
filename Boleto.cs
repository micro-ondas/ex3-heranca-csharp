class Boleto : IPagamento
{
    public void Pagar(double valor)
    {
        Console.WriteLine($"pagando com Boleto: R${valor}");
    }
}