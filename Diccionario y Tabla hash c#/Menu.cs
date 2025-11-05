using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diccionario_y_Tabla_hash_c_
{
    class Menu
    {
        private TablaHash tabla;
        private Diccionario diccionario;

        public Menu()
        {
            tabla = new TablaHash();
            diccionario = new Diccionario();
        }

        public void Iniciar()
        {
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("1. Insertar en Tabla Hash");
                Console.WriteLine("2. Buscar en Tabla Hash");
                Console.WriteLine("3. Eliminar de Tabla Hash");
                Console.WriteLine("4. Mostrar Tabla Hash");
                Console.WriteLine("5. Limpiar Tabla Hash");
                Console.WriteLine("6. Contar elementos en Tabla Hash");
                Console.WriteLine("-----------------------------------");
                Console.WriteLine("7. Insertar en Diccionario");
                Console.WriteLine("8. Buscar en Diccionario");
                Console.WriteLine("9. Eliminar de Diccionario");
                Console.WriteLine("10. Mostrar Diccionario");
                Console.WriteLine("11. Limpiar Diccionario");
                Console.WriteLine("12. Contar elementos en Diccionario");
                Console.WriteLine("0. Salir");
                Console.Write("Selecciona una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    //  TABLA HASH 
                    case "1":
                        {
                            Console.Clear();
                            Console.Write("Clave: ");
                            string claveTH = Console.ReadLine();
                            Console.Write("Valor: ");
                            string valorTH = Console.ReadLine();
                            tabla.Insertar(claveTH, valorTH);
                            break;
                        }

                    case "2":
                        {
                            Console.Clear();
                            Console.Write("Clave a buscar: ");
                            string claveTH = Console.ReadLine();

                            string resultadoTH = tabla.Buscar(claveTH);

                            if (resultadoTH != null)
                                Console.WriteLine($"Valor encontrado: {resultadoTH}");
                            else
                                Console.WriteLine("Clave no encontrada.");
                            break;
                        }

                    case "3":
                        {
                            Console.Clear();
                            Console.Write("Clave a eliminar: ");
                            tabla.Eliminar(Console.ReadLine());
                            break;
                        }

                    case "4":
                        {
                            Console.Clear();
                            tabla.Mostrar();
                            break;
                        }

                    case "5":
                        {
                            Console.Clear();
                            tabla.Clear();
                            break;
                        }

                    case "6":
                        {
                            Console.Clear();
                            Console.WriteLine($"Elementos totales en la Tabla Hash: {tabla.Count()}");
                            break;
                        }

                    // DICCIONARIO 
                    case "7":
                        {
                            Console.Clear();
                            Console.Write("Clave: ");
                            string claveDic = Console.ReadLine();
                            Console.Write("Valor: ");
                            string valorDic = Console.ReadLine();
                            diccionario.Insertar(claveDic, valorDic);
                            break;
                        }

                    case "8":
                        {
                            Console.Clear();
                            Console.Write("Clave a buscar: ");
                            string claveDic = Console.ReadLine();

                            string resultadoDic = diccionario.Buscar(claveDic);

                            if (resultadoDic != null)
                                Console.WriteLine($"Valor encontrado: {resultadoDic}");
                            else
                                Console.WriteLine("Clave no encontrada.");
                            break;
                        }

                    case "9":
                        {
                            Console.Clear();
                            Console.Write("Clave a eliminar: ");
                            diccionario.Eliminar(Console.ReadLine());
                            break;
                        }

                    case "10":
                        {
                            Console.Clear();
                            diccionario.Mostrar();
                            break;
                        }

                    case "11":
                        {
                            Console.Clear();
                            diccionario.Clear();
                            break;
                        }

                    case "12":
                        {
                            Console.Clear();
                            Console.WriteLine($"Elementos totales en el Diccionario: {diccionario.Count()}");
                            break;
                        }

                    case "0":
                        {
                            Console.Clear();
                            Console.WriteLine("Saliendo del programa...");
                            return;
                        }

                    default:
                        {
                            Console.WriteLine("Opción no válida.");
                            break;
                        }
                }
                Console.WriteLine("\nPresiona cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }
    }
}