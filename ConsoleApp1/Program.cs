using ConsoleApp1;
using System.Collections.Generic;
using System.Text;

internal class Program
{
    static void Main()
    {
        Produto pd1 = new Produto();
        Console.WriteLine("Digite o nome do produto: ");
        pd1.Nome = Console.ReadLine();
        Console.WriteLine("Digite o Preço do produto: ");
        pd1.Preco = double.Parse(Console.ReadLine());
        Console.WriteLine("Digite a Categoria do Produto: ");
        pd1.Categoria = Console.ReadLine();
        Console.WriteLine("Digite o peso do Produto: ");
        pd1.Peso = double.Parse(Console.ReadLine());
        Console.WriteLine($"Produto: {pd1.Nome}\nPreço: {pd1.Preco}\nCategoria: {pd1.Categoria}\n");


        Cliente ps1 = new Cliente();
        Console.WriteLine("Digite seu nome: ");
        ps1.nome = Console.ReadLine();
        Console.WriteLine("Digite sua Cidade: ");
        ps1.cidade = Console.ReadLine();
        Console.WriteLine("Digite sua data de nascimento: ");
        ps1.nascimento = int.Parse(Console.ReadLine());
        Console.WriteLine($"Olá {ps1.nome}.\nSeja bem vindo ao Martking!");

        Pedido ped1 = new Pedido();
        Console.WriteLine("Digite o número do pedido: ");
        ped1.NumeroPedido = int.Parse(Console.ReadLine());
        Console.WriteLine("Digite a quantidade do produto: ");
        ped1.Quantidade = int.Parse(Console.ReadLine());
        ped1.DescontoPercentual = 10;

        Loja lj1 = new Loja();
        Console.WriteLine("Digite o nome da loja: ");
        lj1.Nome = Console.ReadLine();
        Console.WriteLine("Digite a Cidade da Loja: ");
        lj1.Cidade = Console.ReadLine();
        lj1.TaxaEntrega = 20;

        double valorBruto = pd1.Preco * ped1.Quantidade;
        double valorDesconto = valorBruto * (ped1.DescontoPercentual / 100);
        double valorFinal = valorBruto - valorDesconto;
        double pesoTotal = pd1.Peso * ped1.Quantidade;

        if (ps1.nascimento < 18)
        {
            valorFinal -= valorFinal * 0.05;
        }

        if (pesoTotal > 10)
        {
            lj1.TaxaEntrega += 15;
        }

        double valorTotal = valorFinal + lj1.TaxaEntrega;

        Console.WriteLine("Produto: " + pd1.Nome);
        Console.WriteLine("Cliente: " + ps1.nome);
        Console.WriteLine("Quantidade: " + ped1.Quantidade);

        Console.WriteLine("Valor Bruto: " + valorBruto);
        Console.WriteLine("Desconto: " + valorDesconto);
        Console.WriteLine("Valor Final: " + valorFinal);
        Console.WriteLine("Taxa de Entrega: " + lj1.TaxaEntrega);
        Console.WriteLine("Peso Total: " + pesoTotal);
        Console.WriteLine("Valor Total: " + valorTotal);

    }
}

