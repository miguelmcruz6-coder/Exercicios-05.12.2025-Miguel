using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace Aula_05._12._2025
{
    public class Funcoes
    {
        public void ExibirMensagem() // Exercício 1
        {
            Console.WriteLine("Bem vindo a Main");
        }
        public void Saudacao(string nome) // Exercício 2
        {
            Console.WriteLine($"Bem vindo {nome}");
        }
        public double GerarNumeroAleatorio() // Exercício 3
        {
            var random = new Random();
            return random.Next(1, 100);
        }
        public double Somar(int n1, int n2) // Exercício 4
        {
            return n1 + n2;
        }
        public bool EhPar(int n) // Exercício 5
        {
            bool parOuImpar = false;
            if (n % 2 == 0)
            {
                parOuImpar = true;
            }
            return parOuImpar;
        }
        public double Media(double n1, double n2, double n3) // Exercício 6
        {
            return (n1 + n2 + n3) / 3;
        }
        public string ClassificarIdade(int idade) // Exercício 7
        {
            if(idade <= 12)
            {
                return "criança";
            }
            else if(idade < 18)
            {
                return "adolescente";
            }
            else if(idade < 60)
            {
                return "adulto";
            }
            else
            {
                return "idoso";
            }
        }
        public int MaiorNumero(int[] numeros) // Exercício 8
        {
            Array.Sort(numeros);
            return numeros[4];
        }
        public double Dobrar(ref int valor) // Exercício 9
        {
            return valor * 2;
        }
        public void Menu() // Exercício 10
        {
            Console.WriteLine("\n1 - Somar");
            Console.WriteLine("2 - Subtrair");
            Console.WriteLine("3 - Multiplicar");
            Console.WriteLine("4 - Sair\n");
        }
        public double Subtrair(int n1, int n2) // Exercício 4
        {
            return n1 - n2;
        }
        public double Multiplicar(int n1, int n2) // Exercício 4
        {
            return n1 * n2;
        }
    }
}