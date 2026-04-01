using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex2Curso
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Soma();
            //Area();
            //Produto();
            Salario();
            
        }

        /*
            Faça um programa para ler dois valores inteiros, 
            e depois mostrar na tela a soma desses números com uma mensagem explicativa.
       */

        static void Soma()
        {
            Console.WriteLine("Escreva dois numeros para serem somados: ");
            string[] vet = Console.ReadLine().Split(' ');
            int n1 = int.Parse(vet[0]);
            int n2 = int.Parse(vet[1]);
            var soma = n1 + n2;
            Console.WriteLine("O resultado dessa soma é: " + soma);
        }
        /* 
            Faça um programa para ler o valor do raio de um círculo, e depois mostrar o valor da área deste círculo com quatro 
            casas decimais.
            Fórmula da área: area = π . raio2
            Considere o valor de π = 3.14159
        */
        static void Area()
        {
            Console.WriteLine("Escreva o valor do raio de um circulo: ");
            double raio = double.Parse(Console.ReadLine());
            double pi = 3.14159;
            double area = pi * (Math.Pow(raio, raio));
            Console.WriteLine("O valor da aréa desse circulo é: " + area.ToString("F4"));
        }
        /*  
            Fazer um programa para ler quatro valores inteiros A, B, C e D. A seguir, calcule e mostre a diferença do produto 
            de A e B pelo produto de C e D segundo a fórmula: DIFERENCA = (A * B - C * D). 
        */
        static void Produto()
        {
            Console.WriteLine("Escreva 4 numeros para descobrir a diferença do produto entre A e B e o produto de C e D: ");
            string[] vet = Console.ReadLine().Split(' ');
            int a = int.Parse(vet[0]);
            int b = int.Parse(vet[1]);
            int c = int.Parse(vet[2]);
            int d = int.Parse(vet[3]);
            double prod1 = a * b;
            Console.WriteLine("O valor da multiplicação entre A e B é: " + prod1);
            double prod2 = c * d;
            Console.WriteLine("O valor da multiplicação entre C e D é: " + prod2);
            double dif = prod1 - prod2;
            Console.WriteLine("A Diferença do produto entre A*B - C*D é: " + dif);

        }
        /*  
            Fazer um programa que leia o número de um funcionário, seu número de horas trabalhadas, o valor que recebe por 
            hora e calcula o salário desse funcionário. A seguir, mostre o número e o salário do funcionário, com duas casas 
            decimais. 
        */

        static void Salario()
        {

            Console.WriteLine("Escreva o numero do funcionario: ");
            int num = int.Parse(Console.ReadLine());
            Console.WriteLine("Qual foi a quantidade de horas trabalhadas?: ");
            int horas = int.Parse(Console.ReadLine());
            Console.WriteLine("Valor que funcionario recebe por hora: ");
            double valHora = double.Parse(Console.ReadLine());

            double salario = valHora * horas;

            Console.WriteLine(num);
            Console.WriteLine("Esse funcionario recebeu: R$ " + salario.ToString("F2"));
           
        }
    }
}
