class Pix : IPagamento
{
    public void Pagar(double valor)
    {
        Console.WriteLine($"pagando com Pix: R${valor}");
    }
}