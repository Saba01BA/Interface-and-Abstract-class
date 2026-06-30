namespace Interface
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankTransferPayment bankTransferPayment= new BankTransferPayment();
            CardPayment cardPayment = new CardPayment();
            CryptoPayment cryptoPayment = new CryptoPayment();

            bankTransferPayment.ProcessPayment(100);
            cardPayment.ProcessPayment(100);
            cryptoPayment.ProcessPayment(100);
            cryptoPayment.LogTransaction(100);
        }
    }
}
