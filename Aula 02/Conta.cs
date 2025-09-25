public class Conta
{
    public int _id;
    public string _agencia;
    public int _nConta;
    public string _nome;
    public double _saldo;



    public void Deposito(double valorAcrecido)
    {
        if (valorAcrecido > 0)
        {
            Console.WriteLine("\n======================================================\n" +
                              "==           SALDO DEPOSITADO COM SUCESSO            ==\n" +
                              "========================================================");
            _saldo += valorAcrecido;
        }
        else
        {
            Console.WriteLine("\n======================================================\n" +
                              "==     SALDOS NEGATIVOS NÃO PODEM SER DEPOSITADOS     ==\n" +
                              "========================================================");
        }
        
    }

    public void Saque(double valor)
    {
        if (valor >= 0 && _saldo >= valor)
        {
            Console.WriteLine("\n======================================================\n" +
                              "==           SAQUE REALIZADO COM SUCESSO              ==\n" +
                              "========================================================");
            _saldo -= valor;
            
        }
        else
        {
            Console.WriteLine("\n======================================================\n" +
                              "==           SALDOS NEGATIVOS NÃO PODEM SER SACADOS            ==\n" +
                              "========================================================");
        }
    }
}