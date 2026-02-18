using System;

namespace SistemaControleClientes
{
    // --- CLASSE BASE ---
    class Clientes
    {
        public string nome;
        public string endereco;
        protected float valor;
        protected float valor_imposto;
        protected float total;

        public virtual void Pagar_Imposto(float v)
        {
            this.valor = v;
            this.valor_imposto = v * 0.1f;
            this.total = this.valor + this.valor_imposto;
        }

        public virtual void MostrarDetalhes()
        {
            Console.WriteLine($"Nome: {this.nome}");
            Console.WriteLine($"Endereço: {this.endereco}");
            Console.WriteLine($"Valor Bruto: {this.valor:C}");
            Console.WriteLine($"Imposto: {this.valor_imposto:C}");
            Console.WriteLine($"Total a Pagar: {this.total:C}");
        }
    }

    // --- PESSOA FÍSICA ---
    class Pessoa_Fisica : Clientes
    {
        public string cpf;
        public string rg;

        public override void Pagar_Imposto(float v)
        {
            this.valor = v;
            this.valor_imposto = this.valor * 0.15f;
            this.total = this.valor + this.valor_imposto;
        }

        public override void MostrarDetalhes()
        {
            base.MostrarDetalhes();
            Console.WriteLine($"CPF: {this.cpf}");
            Console.WriteLine($"RG: {this.rg}");
        }
    }

    // --- PESSOA JURÍDICA ---
    class Pessoa_Juridica : Clientes
    {
        public string cnpj;
        public string ie;

        public override void Pagar_Imposto(float v)
        {
            this.valor = v;
            this.valor_imposto = this.valor * 0.20f;
            this.total = this.valor + this.valor_imposto;
        }

        public override void MostrarDetalhes()
        {
            base.MostrarDetalhes();
            Console.WriteLine($"CNPJ: {this.cnpj}");
            Console.WriteLine($"IE: {this.ie}");
        }
    }

    // --- PROGRAMA PRINCIPAL ---
    class Program
    {
        static void Main(string[] args)
        {
            string opcao = "";

            while (opcao != "3")
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA DE CONTROLE DE CLIENTES ===");
                Console.WriteLine("1 - Pessoa Física");
                Console.WriteLine("2 - Pessoa Jurídica");
                Console.WriteLine("3 - Sair");
                Console.Write("Escolha uma opção: ");
                opcao = Console.ReadLine();

                if (opcao == "1")
                {
                    Pessoa_Fisica pf = new Pessoa_Fisica();
                    Console.WriteLine("\n--- Cadastro Pessoa Física ---");
                    Console.Write("Nome: "); pf.nome = Console.ReadLine();
                    Console.Write("Endereço: "); pf.endereco = Console.ReadLine();
                    Console.Write("CPF: "); pf.cpf = Console.ReadLine();
                    Console.Write("RG: "); pf.rg = Console.ReadLine();
                    Console.Write("Valor de Compra: ");
                    pf.Pagar_Imposto(float.Parse(Console.ReadLine()));
                    Console.WriteLine("\n--- Resultado ---");
                    pf.MostrarDetalhes();
                }
                else if (opcao == "2")
                {
                    Pessoa_Juridica pj = new Pessoa_Juridica();
                    Console.WriteLine("\n--- Cadastro Pessoa Jurídica ---");
                    Console.Write("Nome: "); pj.nome = Console.ReadLine();
                    Console.Write("Endereço: "); pj.endereco = Console.ReadLine();
                    Console.Write("CNPJ: "); pj.cnpj = Console.ReadLine();
                    Console.Write("IE: "); pj.ie = Console.ReadLine();
                    Console.Write("Valor de Compra: ");
                    pj.Pagar_Imposto(float.Parse(Console.ReadLine()));
                    Console.WriteLine("\n--- Resultado ---");
                    pj.MostrarDetalhes();
                }
                else if (opcao != "3")
                {
                    Console.WriteLine("Opção inválida!");
                }

                if(opcao != "3") { Console.ReadKey(); }
            }
        }
    }
}