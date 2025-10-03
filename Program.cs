using System;
using System.Security.Cryptography;

namespace Atividade
{
     class Program
    {
        
        public static void Main(string[] args)
        {
            Console.WriteLine("Informar Nome");
            string nome = Console.ReadLine();
            Console.WriteLine("Informar Endereco");
            string endereco = Console.ReadLine();

            Console.WriteLine("Pessoa Fisica(f ou Pessoa Juridica(j))");
            string tipo = Console.ReadLine();

            if (tipo == "f")
            {
                PessoaFisica pf = new PessoaFisica();

                pf.Nome = nome;
                pf.Endereco = endereco;

                Console.WriteLine("Informar CPF");
                pf.Cpf = Console.ReadLine();
                Console.WriteLine("Informar RG");
                pf.Rg = Console.ReadLine();


                Console.WriteLine("Informar o Valor  da Compra ");
                pf.Valor = float.Parse(Console.ReadLine());

                pf.PagarImposto(pf.Valor);

                Console.WriteLine("Nome:"  + pf.Nome);
                Console.WriteLine("Endereco:" + pf.Endereco);
                Console.WriteLine("CPF:" + pf.Cpf);
                Console.WriteLine("RG:" + pf.Rg);
                Console.WriteLine("Valor de Compra:" + pf.Valor.ToString("c"));
                Console.WriteLine("Valor de Imposto:" + pf.ValorImposto.ToString("c"));
                Console.WriteLine("Total a Pagar:" + pf.Total.ToString("c"));

            }
            else if (tipo == "j")
            {
               
                PessoaJuridica pj = new PessoaJuridica();

                pj.Nome = nome;
                pj.Endereco = endereco;

                Console.WriteLine("Informar CNPJ");
                pj.Cnpj = Console.ReadLine();
                Console.WriteLine("Informar Ie");
                pj.Ie = Console.ReadLine();


                Console.WriteLine("Informar O Valor da Compra ");
                pj.Valor = float.Parse(Console.ReadLine());

                pj.PagarImposto(pj.Valor);

                Console.WriteLine("Nome:"  + pj.Nome);
                Console.WriteLine("Endereco:" + pj.Endereco);
                Console.WriteLine("CNPJ:" + pj.Cnpj);
                Console.WriteLine("Ie:" + pj.Ie);
                Console.WriteLine("Valor de Compra:" + pj.Valor.ToString("c"));
                Console.WriteLine("Valor de Imposto:" + pj.ValorImposto.ToString("c"));
                Console.WriteLine("Total a Pagar:" + pj.Total.ToString("c"));

            }
            else
            {
                Console.WriteLine("Valor informado de forma correta");
            }
        }
    }
}
