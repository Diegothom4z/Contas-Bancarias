

/*

Console.WriteLine("\n- Informe o valor para deposito:");
double deposito = Convert.ToDouble(Console.ReadLine());
conta.Deposito(deposito);
Console.WriteLine($"- O seu saldo em conta é de: R${conta._saldo}");
Console.ReadKey();

Console.WriteLine("\n- Informe o valor para saque:");
double saque = Convert.ToDouble(Console.ReadLine());
conta.Saque(saque);
Console.WriteLine($"- O seu saldo em conta é de: R${conta._saldo}");
Console.ReadKey();

*/



List<Conta> lista = new List<Conta>();

//quanto condição for verdadeira o codigo executa em loop
while (true)
{
    Conta conta = new Conta();
    Console.WriteLine("- Informe o Id: ");
    conta._id = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("- Informe sua agência: ");
    conta._agencia = Console.ReadLine();
    Console.WriteLine("- Informe o numero da conta: ");
    conta._nConta = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("- Informe o nome do proprietario: ");
    conta._nome = Console.ReadLine();
    Console.WriteLine("- Informe o saldo em conta: ");
    conta._saldo = Convert.ToDouble(Console.ReadLine());

    lista.Add(conta);

    Console.WriteLine("Digite 1 para cadastrar nova conta e 0 para sair");
    int opc = Convert.ToInt32(Console.ReadLine());

    // se a var 'opc' for igual a 0
    if (opc == 0)
    {
        break;
    }
}

while (true)
{
    Console.WriteLine("Deseja realizar operação nas contas? 1 para SIM e o para NÃO");
    int opc = Convert.ToInt32(Console.ReadLine());

    if (opc == 0)
    {
        break;
    }
    else
    {
        Console.WriteLine("Digitr o ID da conta para realizar a operação");
        int IDInformado = Convert.ToInt32(Console.ReadLine());
        Conta conta = lista.First(x => x._id == IDInformado);
        Console.WriteLine(conta._id +" "+ conta._nome +" "+ conta._saldo);

        Console.WriteLine("Digite 1 para depositar e 2 para sacar");
        int operacao = Convert.ToInt32(Console.ReadLine());
        if (operacao == 1)
        {
            Console.WriteLine("Digite o valor para depositar");
            double valor = Convert.ToDouble(Console.ReadLine());
            conta.Deposito(valor);
        }
        else if (operacao == 2)
        {
            Console.WriteLine("Digite o valor para sacar");
            double valor = Convert.ToDouble(Console.ReadLine());
            conta.Saque(valor);
        }
    }
}

foreach(Conta conta in lista)
{
    Console.WriteLine(conta._id +" "+ conta._nome +" "+ conta._saldo);
}