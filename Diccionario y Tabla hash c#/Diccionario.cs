using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diccionario_y_Tabla_hash_c_
{
    internal class Diccionario
    {
        private Dictionary<string, string> datos;

        public Diccionario()
        {
            datos = new Dictionary<string, string>();
        }

        public void Insertar(string clave, string valor)
        {
            if (datos.ContainsKey(clave))
                Console.WriteLine($"La clave '{clave}' ya existe. El valor se remlazara.");
            datos[clave] = valor;
        }

        public string Buscar(string clave)
        {
            return datos.ContainsKey(clave) ? datos[clave] : null;
        }

        public bool Eliminar(string clave)
        {
            return datos.Remove(clave);
        }

        public void Mostrar()
        {
            Console.WriteLine("\nDICCIONARIO");
            if (datos.Count == 0)
            {
                Console.WriteLine("El diccionario está vacío.");
                return;
            }

            foreach (var par in datos)
                Console.WriteLine($"{par.Key} {par.Value}");
        }
        public void Clear()
        {
            datos.Clear();
            Console.WriteLine("El diccionario ha sido limpiado por completo.");
        }
        public int Count()
        {
            return datos.Count;
        }
    }
}

