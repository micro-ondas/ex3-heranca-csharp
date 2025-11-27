
class Program
{
    private static void Main(string[] args)
    {
        List<IPagamento> PagarTipos = new List<IPagamento>();

        IPagamento m1 = new Pix();
        IPagamento m2 = new CartaoCredito();
        IPagamento m3 = new Boleto();

        PagarTipos.AddRange(m1, m2, m3);

        foreach (var item in PagarTipos)
        {
            item.Pagar(20);
        }
    }
}