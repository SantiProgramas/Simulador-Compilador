using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFdeC
{
    public class Automata
    {
        // Clase para representar un estado del autómata
        public class Estado
        {
            public int id { get; set; }
            public HashSet<Transicion> Transiciones { get; } = new HashSet<Transicion>();
            public bool EsFinal { get; set; }
            private static int idcontador = 0;

            public Estado()
            {
                id = idcontador++;
            }

            //Decrementar contador para el caso de concatenación
            public static void DecrementarContador()
            {
                idcontador--;
            }
        }

        // Clase para representar una transición entre estados
        public class Transicion
        {
            public char Simbolo { get; set; }
            public Estado EstadoDestino { get; set; }
        }

        // Propiedades para el estado inicial y final del autómata
        public Estado EstadoInicial { get; set; }
        public Estado EstadoFinal { get; set;  }

        // Constructor que permite inicializar el autómata con el estado inicial y final
        public Automata(Estado estadoInicial, Estado estadoFinal)
        {
            EstadoInicial = estadoInicial;
            EstadoFinal = estadoFinal;
        }

        public static HashSet<Estado> GetAllReachableStates(Automata automata)
        {
            var reachableStates = new HashSet<Estado>();
            var stack = new Stack<Estado>();
            var visited = new HashSet<Estado>();

            // Iniciamos desde el estado inicial del autómata
            stack.Push(automata.EstadoInicial);

            // Iteramos hasta que no queden más estados por visitar
            while (stack.Count > 0)
            {
                var currentState = stack.Pop();

                // Agregamos el estado actual al conjunto de estados alcanzables
                reachableStates.Add(currentState);

                // Marcar el estado actual como visitado
                visited.Add(currentState);

                // Iteramos sobre las transiciones del estado actual
                foreach (var transicion in currentState.Transiciones)
                {
                    // Si el estado destino de la transición no ha sido visitado aún, lo agregamos a la pila
                    if (!visited.Contains(transicion.EstadoDestino))
                    {
                        stack.Push(transicion.EstadoDestino);
                    }
                }
            }

            return reachableStates;
        }


        // Método para construir un autómata a partir de una expresión regular
        public static Automata FromExpresionRegular(string regex)
        {
            Stack<Automata> stack = new Stack<Automata>();

            foreach (char c in regex)
            {
                if (c == '|')
                {
                    Automata automata2 = stack.Pop();
                    Automata automata1 = stack.Pop();
                    Automata nuevoAutomata = new Automata(new Estado(), new Estado());
                    nuevoAutomata.EstadoInicial.Transiciones.Add(new Transicion { Simbolo = 'ε', EstadoDestino = automata1.EstadoInicial });
                    nuevoAutomata.EstadoInicial.Transiciones.Add(new Transicion { Simbolo = 'ε', EstadoDestino = automata2.EstadoInicial });
                    automata1.EstadoFinal.Transiciones.Add(new Transicion { Simbolo = 'ε', EstadoDestino = nuevoAutomata.EstadoFinal });
                    automata2.EstadoFinal.Transiciones.Add(new Transicion { Simbolo = 'ε', EstadoDestino = nuevoAutomata.EstadoFinal });
                    stack.Push(nuevoAutomata);
                }
                else if (c == '*')
                {
                    Automata automata = stack.Pop();
                    Automata nuevoAutomata = new Automata(new Estado(), new Estado());
                    nuevoAutomata.EstadoInicial.Transiciones.Add(new Transicion { Simbolo = 'ε', EstadoDestino = automata.EstadoInicial });
                    automata.EstadoFinal.Transiciones.Add(new Transicion { Simbolo = 'ε', EstadoDestino = automata.EstadoInicial });
                    automata.EstadoFinal.Transiciones.Add(new Transicion { Simbolo = 'ε', EstadoDestino = nuevoAutomata.EstadoFinal });
                    nuevoAutomata.EstadoInicial.Transiciones.Add(new Transicion { Simbolo = 'ε', EstadoDestino = nuevoAutomata.EstadoFinal });
                    stack.Push(nuevoAutomata);
                }
                else if (c == '&')
                {
                    Automata automata2 = stack.Pop();
                    Automata automata1 = stack.Pop();

                    // Fusionar los estados finales e iniciales
                    automata1.EstadoFinal.Transiciones.UnionWith(automata2.EstadoInicial.Transiciones);

                    Estado nuevoEstadoFinal = automata2.EstadoFinal;

                    automata2.EstadoInicial = automata2.EstadoFinal;

                    automata2.EstadoFinal = nuevoEstadoFinal;


                    // Actualizar el estado final del autómata combinado
                    stack.Push(new Automata(automata1.EstadoInicial, nuevoEstadoFinal));

                    // Llamada para decrementar el contador
                    Estado.DecrementarContador();
                }
                else if (c == '+')
                {
                    Automata automata = stack.Pop();
                    Automata nuevoAutomata = new Automata(new Estado(), new Estado());
                    nuevoAutomata.EstadoInicial.Transiciones.Add(new Transicion { Simbolo = 'ε', EstadoDestino = automata.EstadoInicial });
                    automata.EstadoFinal.Transiciones.Add(new Transicion { Simbolo = 'ε', EstadoDestino = automata.EstadoInicial });
                    automata.EstadoFinal.Transiciones.Add(new Transicion { Simbolo = 'ε', EstadoDestino = nuevoAutomata.EstadoFinal });
                    stack.Push(nuevoAutomata);
                }
                else if (c == '?')
                {
                    Automata automata = stack.Pop();
                    Automata nuevoAutomata = new Automata(new Estado(), new Estado());
                    nuevoAutomata.EstadoInicial.Transiciones.Add(new Transicion { Simbolo = 'ε', EstadoDestino = automata.EstadoInicial });
                    nuevoAutomata.EstadoInicial.Transiciones.Add(new Transicion { Simbolo = 'ε', EstadoDestino = nuevoAutomata.EstadoFinal });
                    automata.EstadoFinal.Transiciones.Add(new Transicion { Simbolo = 'ε', EstadoDestino = nuevoAutomata.EstadoFinal });
                    stack.Push(nuevoAutomata);
                }
                else
                {
                    Automata automata = new Automata(new Estado(), new Estado());
                    automata.EstadoInicial.Transiciones.Add(new Transicion { Simbolo = c, EstadoDestino = automata.EstadoFinal });
                    stack.Push(automata);
                }
            }

            Automata resultado = stack.Pop();
            resultado.EstadoFinal.EsFinal = true;
            return resultado;
        }

        public int ContarTransicionesEpsilon()
        {
            int count = 0;
            var visitedStates = new HashSet<Estado>();
            var stack = new Stack<Estado>();
            stack.Push(EstadoInicial);

            while (stack.Count > 0)
            {
                var currentState = stack.Pop();
                visitedStates.Add(currentState);

                foreach (var transicion in currentState.Transiciones)
                {
                    if (transicion.Simbolo == 'ε')
                        count++;

                    if (!visitedStates.Contains(transicion.EstadoDestino))
                        stack.Push(transicion.EstadoDestino);
                }
            }

            return count;
        }

        public int ObtenerNumeroTotalEstados()
        {
            var visitedStates = new HashSet<Estado>();
            var stack = new Stack<Estado>();
            stack.Push(EstadoInicial);

            while (stack.Count > 0)
            {
                var currentState = stack.Pop();
                visitedStates.Add(currentState);

                foreach (var transicion in currentState.Transiciones)
                {
                    if (!visitedStates.Contains(transicion.EstadoDestino))
                        stack.Push(transicion.EstadoDestino);
                }
            }

            return visitedStates.Count;
        }

        // Método para obtener el número total de transiciones
        public int ObtenerNumeroTotalTransiciones()
        {
            int count = 0;
            var visitedTransitions = new HashSet<Transicion>();
            var visitedStates = new HashSet<Estado>();
            var stack = new Stack<Estado>();
            stack.Push(EstadoInicial);

            while (stack.Count > 0)
            {
                var currentState = stack.Pop();
                visitedStates.Add(currentState);

                foreach (var transicion in currentState.Transiciones)
                {
                    count++;
                    visitedTransitions.Add(transicion);

                    if (!visitedStates.Contains(transicion.EstadoDestino))
                        stack.Push(transicion.EstadoDestino);
                }
            }

            return count;
        }
        //AFD 

        ///////   AFD    ///////
        public static Automata ConvertToDFA(Automata afn)
        {
            var dfa = new Automata(new Estado(), new Estado());
            var estadoInicialDFA = EpsilonClosure(afn, new HashSet<Estado> { afn.EstadoInicial });
            //var estadosDFA = new Dictionary<HashSet<Estado>, Estado>();
            var estadosDFA = new Dictionary<HashSet<Estado>, Estado>(new EstadoHashSetComparer());

            var colaEstadosDFA = new Queue<HashSet<Estado>>();
            colaEstadosDFA.Enqueue(estadoInicialDFA);
            estadosDFA.Add(estadoInicialDFA, dfa.EstadoInicial);

            var alfabeto = GetAlphabet(afn); // Obtener el alfabeto del AFN

            while (colaEstadosDFA.Count > 0)
            {
                var estadosAFN = colaEstadosDFA.Dequeue();
                var estadoActualDFA = estadosDFA[estadosAFN];

                foreach (var simbolo in alfabeto)
                {
                    var estadosDestinoAFN = EpsilonClosure(afn, Move(afn, estadosAFN, simbolo));
                    if (estadosDestinoAFN.Count != 0)
                    {
                        if (!estadosDFA.ContainsKey(estadosDestinoAFN))
                        {
                            var nuevoEstadoDFA = new Estado();
                            estadosDFA.Add(estadosDestinoAFN, nuevoEstadoDFA);
                            colaEstadosDFA.Enqueue(estadosDestinoAFN);
                        }

                        // Agregar transición para el símbolo actual
                        estadoActualDFA.Transiciones.Add(new Transicion
                        {
                            Simbolo = simbolo,
                            EstadoDestino = estadosDFA[estadosDestinoAFN]
                        });
                    }
                }
            }

            // Identificación de estados finales del AFD
            foreach (var estadoDFA in estadosDFA)
            {
                estadoDFA.Value.EsFinal = estadoDFA.Key.Any(estado => estado.EsFinal);
            }

            return dfa;
        }


        public static HashSet<Estado> EpsilonClosure(Automata automata, HashSet<Estado> estados)
        {
            var closure = new HashSet<Estado>(estados);
            var cola = new Queue<Estado>(estados);

            while (cola.Count > 0)
            {
                var estado = cola.Dequeue();
                foreach (var transicion in estado.Transiciones)
                {
                    if (transicion.Simbolo == 'ε' && !closure.Contains(transicion.EstadoDestino))
                    {
                        closure.Add(transicion.EstadoDestino);
                        cola.Enqueue(transicion.EstadoDestino);
                    }
                }
            }

            return closure;
        }

        // Método para calcular el conjunto de estados alcanzables desde un conjunto de estados dado un símbolo
        public static HashSet<Estado> Move(Automata automata, HashSet<Estado> estados, char simbolo)
        {
            var alcanzables = new HashSet<Estado>();

            foreach (var estado in estados)
            {
                foreach (var transicion in estado.Transiciones)
                {
                    if (transicion.Simbolo == simbolo)
                    {
                        alcanzables.Add(transicion.EstadoDestino);
                    }
                }
            }

            return alcanzables;
        }

        // Método para obtener el alfabeto del autómata
        public static HashSet<char> GetAlphabet(Automata automata)
        {
            HashSet<Estado> estados = GetAllReachableStates(automata);
            var alphabet = new HashSet<char>();

            foreach (var estado in estados)
            {
                foreach (var transicion in estado.Transiciones)
                {
                    if (transicion.Simbolo != 'ε')
                    {
                        alphabet.Add(transicion.Simbolo);
                    }
                }
            }

            return alphabet;
        }

        public class EstadoHashSetComparer : IEqualityComparer<HashSet<Estado>>
        {
            public bool Equals(HashSet<Estado> x, HashSet<Estado> y)
            {
                // Verifica si los dos conjuntos contienen los mismos elementos sin importar el orden
                return x.SetEquals(y);
            }

            public int GetHashCode(HashSet<Estado> obj)
            {
                // Devuelve un hash code basado en los elementos del conjunto
                int hashCode = 0;
                foreach (var estado in obj)
                {
                    hashCode ^= estado.GetHashCode(); // XOR hash codes de los estados
                }
                return hashCode;
            }
        }

        public bool ValidarCadena(string cadena)
        {
            var estadoActual = EstadoInicial;

            foreach (var simbolo in cadena)
            {
                // Busca la transición para el símbolo actual
                var transicion = estadoActual.Transiciones.FirstOrDefault(t => t.Simbolo == simbolo);

                // Si no hay transición, la cadena no es válida
                if (transicion == null)
                    return false;

                // Avanza al siguiente estado
                estadoActual = transicion.EstadoDestino;
            }

            // Verifica si el estado actual es un estado final
            return estadoActual.EsFinal;
        }

    }
}
