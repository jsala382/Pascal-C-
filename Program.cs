using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Curso_de_netcore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int filas = 5;
            int columnas = 5;
            int[,] pascal = new int[filas, columnas];
            for(int i = 0; i < filas; i++)
            {
                for(int espacios = 0; espacios < filas - 1; espacios++)
                {
                    Console.WriteLine(" ");
                }
                for(int j = 0; j  < i; j++)
                {
                   if( j == 0 ||  j == i)
                    {
                        pascal[i, j] = 1;
                    }
                    else
                    {
                        pascal[i, j] = pascal [i - 1, j - 1] + pascal[i - 1, j];
                    }
                    Console.Write(pascal[i,j]+ " ");
                }
                Console.WriteLine();
            }
        }
    }
}
