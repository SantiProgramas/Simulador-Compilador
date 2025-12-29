using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFdeC
{
    public class ConjuntosPyS
    {
        public class FirstSet
        {
            private Dictionary<string, HashSet<string>> sets;

            // Constructor
            public FirstSet()
            {
                sets = new Dictionary<string, HashSet<string>>();
            }

            // Método para agregar un conjunto primero
            public void Add(string symbol, HashSet<string> set)
            {
                sets[symbol] = set;
            }

            // Método para obtener el conjunto primero de un símbolo
            public HashSet<string> Get(string symbol)
            {
                if (sets.ContainsKey(symbol))
                    return sets[symbol];
                else
                    return new HashSet<string>();
            }
        }

        // Clase para representar los conjuntos siguientes
        public class FollowSet
        {
            private Dictionary<string, HashSet<string>> sets;

            // Constructor
            public FollowSet()
            {
                sets = new Dictionary<string, HashSet<string>>();
            }

            // Método para agregar un conjunto siguiente
            public void Add(string symbol, HashSet<string> set)
            {
                sets[symbol] = set;
            }

            // Método para obtener el conjunto siguiente de un símbolo
            public HashSet<string> Get(string symbol)
            {
                if (sets.ContainsKey(symbol))
                    return sets[symbol];
                else
                    return new HashSet<string>();
            }
        }
    }
}
