
// 

using System.Collections;
using System.Security.AccessControl;
using Aula_05._12._2025;

Funcoes funcoes = new Funcoes();


////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

/////////////////////////////////////////// Exercício 1 ///////////////////////////////////////////

// 1. Função void sem parâmetros

// Crie um método ExibirMensagem que mostre uma mensagem de boas-vindas na tela.
// Chame o método no Main().


funcoes.ExibirMensagem();


/////////////////////////////////////////// Exercício 2 ///////////////////////////////////////////

// 2. Função void com parâmetros

// Crie um método Saudacao que receba um nome e exiba uma mensagem personalizada de saudação.


Console.WriteLine("Digite um nome");
string nome = Console.ReadLine()!;

funcoes.Saudacao(nome);


/////////////////////////////////////////// Exercício 3 ///////////////////////////////////////////

// 3. Função com retorno e sem parâmetros

// Crie uma função chamada GerarNumeroAleatorio que retorne um número inteiro entre 1 e 100.


Console.WriteLine($"\nUm número aleatório entre 1 e 100: {funcoes.GerarNumeroAleatorio()}");


/////////////////////////////////////////// Exercício 4 ///////////////////////////////////////////

// 4. Função com retorno e com parâmetros

// Crie uma função chamada Somar que receba dois números inteiros e retorne o valor da soma.


Console.Write("\nDigite um número: ");
int n1 = int.Parse(Console.ReadLine()!);

Console.Write("Digite um número: ");
int n2 = int.Parse(Console.ReadLine()!);

Console.WriteLine($"A soma dos dois números que você me deu é = {funcoes.Somar(n1, n2)}");


/////////////////////////////////////////// Exercício 5 ///////////////////////////////////////////

// 5. Função que retorna boolean

// Crie uma função chamada EhPar, que receba um número inteiro e retorne true se for par e false caso contrário.


Console.WriteLine("Digite um número inteiro");
int pOuI = int.Parse(Console.ReadLine()!);

Console.WriteLine($"O seu número é par? {funcoes.EhPar(pOuI)}");


/////////////////////////////////////////// Exercício 6 ///////////////////////////////////////////

// 6. Função para calcular média

// Crie uma função chamada Media, que receba três notas do tipo double e retorne a média do aluno.


Console.WriteLine("Digite a primeira nota");
double nota1 = double.Parse(Console.ReadLine()!);

Console.WriteLine("Digite a primeira nota");
double nota2 = double.Parse(Console.ReadLine()!);

Console.WriteLine("Digite a primeira nota");
double nota3 = double.Parse(Console.ReadLine()!);

Console.WriteLine($"A sua média é {funcoes.Media(nota1, nota2, nota3)}");


/////////////////////////////////////////// Exercício 7 ///////////////////////////////////////////

// 7. Função que retorna uma string

// Crie uma função chamada ClassificarIdade, que receba uma idade e retorne uma classificação (criança, adolescente, adulto, idoso).


Console.WriteLine("Digite uma idade");
int idade = int.Parse(Console.ReadLine()!);

Console.WriteLine($"Você é {funcoes.ClassificarIdade(idade)}");


/////////////////////////////////////////// Exercício 8 ///////////////////////////////////////////

// 8. Função que recebe array

// Crie uma função chamada MaiorNumero, que receba um vetor de inteiros e retorne o maior número presente nele.


int[] numeros = new int[5];

Console.WriteLine("Digite 5 números");
for(int i = 0; i < 5; i++)
{
    Console.Write($"Digite o {i + 1}° número: ");
    numeros[i] = int.Parse(Console.ReadLine()!);
}

Console.WriteLine($"O maior número dos números que você digitou é = {funcoes.MaiorNumero(numeros)}");


/////////////////////////////////////////// Exercício 9 ///////////////////////////////////////////

// 9. Função usando ref

// Crie uma função chamada Dobrar, que receba um número inteiro usando o modificador ref e altere o valor para o dobro.


Console.WriteLine("Digite um valor");
int valor = int.Parse(Console.ReadLine()!);
Console.WriteLine($"O dobro do seu valor é = {funcoes.Dobrar(ref valor)}");
Console.WriteLine($"Seu valor original é = {valor}");


/////////////////////////////////////////// Exercício 10 ///////////////////////////////////////////

// 10. Função para exibir menu (void)

// Crie uma função chamada Menu que apenas exiba:

// 1 - Somar
// 2 - Subtrair
// 3 - Multiplicar
// 4 - Sair

int numero1 = 0;
int numero2 = 0;

bool aceso = true;
while (aceso)
{
    funcoes.Menu();
    string resposta = Console.ReadLine()!;

    switch (resposta)
    {
        case "1":
        Console.WriteLine("Digite o primeiro número");
        numero1 = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Digite o primeiro número");
        numero2 = int.Parse(Console.ReadLine()!);
        Console.WriteLine($"Resultado = {funcoes.Somar(numero1, numero2)}");
        break;
        
        case "2":
        Console.WriteLine("Digite o primeiro número");
        numero1 = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Digite o primeiro número");
        numero2 = int.Parse(Console.ReadLine()!);
        Console.WriteLine($"Resultado = {funcoes.Subtrair(numero1, numero2)}");
        break;

        case "3":
        Console.WriteLine("Digite o primeiro número");
        numero1 = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Digite o primeiro número");
        numero2 = int.Parse(Console.ReadLine()!);
        Console.WriteLine($"Resultado = {funcoes.Multiplicar(numero1, numero2)}");
        break;

        case "4":
        Console.WriteLine($"Até mais");
        aceso = false;
        break;

        default: 
        break;
    }
    
    
}




