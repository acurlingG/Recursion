using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recursion_Indirecta
{
    public class Nodo
    {
        public int valor;
        public Nodo izquierdo;
        public Nodo derecho;

        public Nodo(int item)
        {
            valor = item;
            izquierdo = derecho = null;
        }
    }

    public class ArbolBinario
    {
        public Nodo raiz;

        public ArbolBinario()
        {
            raiz = null;
        }

        // Función auxiliar para la recursividad
        private void PreordenRecursivo(Nodo nodo)
        {
            if (nodo != null)  // punto basico
            {
                Console.Write(nodo.valor + " ");
                PreordenRecursivo(nodo.izquierdo);
                PreordenRecursivo(nodo.derecho);
            }
        }

        // Método público para iniciar el recorrido preorden
        public void RecorridoPreorden()
        {
            PreordenRecursivo(raiz);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            ArbolBinario arbol = new ArbolBinario();
            arbol.raiz = new Nodo(1);
            arbol.raiz.izquierdo = new Nodo(2);
            arbol.raiz.derecho = new Nodo(3);
            arbol.raiz.izquierdo.izquierdo = new Nodo(4);
            arbol.raiz.izquierdo.derecho = new Nodo(5);

            Console.WriteLine("Recorrido preorden del árbol binario:");
            arbol.RecorridoPreorden();
        }
    }
}
