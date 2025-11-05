using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diccionario_y_Tabla_hash_c_
{
    internal class TablaHash
    {
        private const int TAMANO = 10; // Tamaño fijo del arreglo principal
        private LinkedList<(string clave, string valor)>[] tabla;

        public TablaHash()
        {
            // Inicializa la tabla con el tamaño definido
            tabla = new LinkedList<(string clave, string valor)>[TAMANO];
        }

        // --- FUNCIÓN HASH ---
        // Convierte la clave en un índice utilizando la suma de sus caracteres ASCII.
        private int FuncionHash(string clave)
        {
            int hash = 0;
            foreach (char c in clave)
                hash += c;
            return hash % TAMANO;
        }

        // --- INSERTAR ---
        // Inserta una nueva pareja (clave, valor) en la tabla.
        // Si la clave ya existe, reemplaza su valor.
        public void Insertar(string clave, string valor)
        {
            int indice = FuncionHash(clave);

            if (tabla[indice] == null)
                tabla[indice] = new LinkedList<(string, string)>();

            foreach (var par in tabla[indice])
            {
                if (par.clave == clave)
                {
                    tabla[indice].Remove(par);
                    break;
                }
            }

            tabla[indice].AddLast((clave, valor));
            Console.WriteLine($"Clave '{clave}' generó índice {indice}");
        }

        // --- BUSCAR ---
        // Devuelve el valor asociado a la clave si existe, o null si no está.
        public string Buscar(string clave)
        {
            int indice = FuncionHash(clave);
            if (tabla[indice] != null)
            {
                foreach (var par in tabla[indice])
                    if (par.clave == clave)
                        return par.valor;
            }
            return null;
        }

        // --- ELIMINAR ---
        // Elimina una entrada según su clave. Devuelve true si se eliminó correctamente.
        public bool Eliminar(string clave)
        {
            int indice = FuncionHash(clave);
            if (tabla[indice] != null)
            {
                foreach (var par in tabla[indice])
                {
                    if (par.clave == clave)
                    {
                        tabla[indice].Remove(par);
                        return true;
                    }
                }
            }
            return false;
        }

        // --- MOSTRAR ---
        // Recorre e imprime todos los índices y sus listas enlazadas.
        public void Mostrar()
        {
            Console.WriteLine("TABLA HASH");
            for (int i = 0; i < TAMANO; i++)
            {
                Console.Write($"[{i}] ");
                if (tabla[i] != null && tabla[i].Count > 0)
                {
                    bool primero = true;
                    foreach (var par in tabla[i])
                    {
                        if (!primero) Console.Write(" -> ");
                        Console.Write($"({par.clave}, {par.valor})");
                        primero = false;
                    }
                }
                else
                    Console.Write("Vacío");

                Console.WriteLine();
            }
        }

        // --- CLEAR ---
        // Elimina todos los elementos de la tabla hash.
        // Si una lista en un índice no existe (null), la ignora.
        public void Clear()
        {
            for (int i = 0; i < TAMANO; i++)
            {
                if (tabla[i] != null)
                    tabla[i].Clear();
            }
            Console.WriteLine("La tabla hash ha sido limpiada por completo.");
        }

        // --- COUNT ---
        // Retorna la cantidad total de pares (clave, valor) almacenados en la tabla.
        public int Count()
        {
            int total = 0;
            for (int i = 0; i < TAMANO; i++)
            {
                if (tabla[i] != null)
                    total += tabla[i].Count;
            }
            return total;
        }
    }
}
