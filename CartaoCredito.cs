class CartaoCredito : IPagamento
{
    public void Pagar(double valor)
    {
        Console.WriteLine($"pagando com Cartao de Credito: R${valor}");
    }
}