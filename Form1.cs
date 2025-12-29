using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static ProyectoFdeC.ConjuntosPyS;
using static ProyectoFdeC.Form1;
using static ProyectoFdeC.Gramatica;

namespace ProyectoFdeC
{
    public partial class Form1 : Form
    {
        Automata auto;
        Automata afd;
        List<string> palabras = new List<string>();
        List<string> simbolos = new List<string>();
        private string[,] tablaM = new string[20, 22];
        private Stack<string> pila = new Stack<string>();
        public Form1()
        {
            InitializeComponent();
            palabras.Add("if");
            palabras.Add("then");
            palabras.Add("else");
            palabras.Add("end");
            palabras.Add("repeat");
            palabras.Add("until");
            palabras.Add("read");
            palabras.Add("write");
            simbolos.Add("+");
            simbolos.Add("-");
            simbolos.Add("*");
            simbolos.Add("/");
            simbolos.Add("=");
            simbolos.Add("<");
            simbolos.Add(">");
            simbolos.Add("(");
            simbolos.Add(")");
            simbolos.Add(";");
            simbolos.Add(":=");
            InicializarTablaM();
        }

        private void InicializarTablaM()
        {
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    tablaM[i, j] = "";
                }
            }
        }
        private int ObtenerPrioridad(char operador)
        {
            switch (operador)
            {
                case '+':
                case '*':
                case '?':
                    return 1;
                case '&':
                    return 2;
                case '|':
                    return 3;
                default:
                    return -1;
            }
        }

        private string ConvertirAPostfija(string expresionInfija)
        {
            Stack<char> pila = new Stack<char>();
            string expresionPostfija = "";
            bool bandera = false;

            foreach (char caracter in expresionInfija)
            {
                switch (caracter)
                {
                    case '(':
                        pila.Push(caracter);
                        break;
                    case ')':
                        while (pila.Count > 0 && pila.Peek() != '(')
                        {
                            expresionPostfija += pila.Pop();
                        }
                        if (pila.Count > 0 && pila.Peek() == '(')
                        {
                            pila.Pop();
                        }
                        break;
                    case '+':
                    case '*':
                    case '?':
                    case '&':
                    case '|':
                        bandera = true;
                        while (bandera)
                        {
                            if (pila.Count == 0 || pila.Peek() == '(' || ObtenerPrioridad(caracter) < ObtenerPrioridad(pila.Peek()))
                            {
                                pila.Push(caracter);
                                bandera = false;
                            }
                            else
                            {
                                expresionPostfija += pila.Pop();
                            }
                        }
                        break;
                    default:
                        expresionPostfija += caracter;
                        break;
                }
            }

            while (pila.Count > 0)
            {
                expresionPostfija += pila.Pop();
            }

            return expresionPostfija;
        }
        private string AgregarConcatenacion(string expresionInfija)
        {
            string expresionConConcatenacion = "";
            for (int i = 0; i < expresionInfija.Length - 1; i++)
            {
                char currentChar = expresionInfija[i];
                char nextChar = expresionInfija[i + 1];
                expresionConConcatenacion += currentChar;

                if (((currentChar == '+' || currentChar == '*' || currentChar == '?') && (char.IsLetterOrDigit(nextChar) || nextChar == '(') || (char.IsLetter(currentChar) && (char.IsLetter(nextChar) || nextChar == '(')) || (currentChar == ')' && (nextChar == '(' || Char.IsLetter(nextChar) || Char.IsDigit(nextChar)))))
                {
                    expresionConConcatenacion += '&';
                }
            }
            expresionConConcatenacion += expresionInfija[expresionInfija.Length - 1];
            return expresionConConcatenacion;
        }

        private string ProcesarCorchetes(string expresionInfija)
        {
            string expresionProcesada = "";
            for (int i = 0; i < expresionInfija.Length; i++)
            {
                if (expresionInfija[i] == '[')
                {
                    int j = i + 1;
                    while (j < expresionInfija.Length && expresionInfija[j] != ']')
                    {
                        j++;
                    }
                    if (j < expresionInfija.Length)
                    {
                        string conjunto = expresionInfija.Substring(i + 1, j - i - 1);
                        string alternancias = ExpandirConjunto(conjunto);
                        expresionProcesada += "(" + alternancias + ")";
                        i = j;
                    }
                    else
                    {
                        expresionProcesada += expresionInfija[i];
                    }
                }
                else
                {
                    expresionProcesada += expresionInfija[i];
                }
            }
            return expresionProcesada;
        }

        private string ExpandirConjunto(string conjunto)
        {
            string alternancias = "";
            bool rango = false;
            char inicio = '\0';
            for (int i = 0; i < conjunto.Length; i++)
            {
                if (conjunto[i] == '-')
                {
                    rango = true;
                    inicio = conjunto[i - 1];
                }
                else if (rango)
                {
                    char fin = conjunto[i];
                    for (char c = inicio; c <= fin; c++)
                    {
                        if (c != alternancias[0])
                        {
                            alternancias += c;
                        }
                        if (c != fin)
                        {
                            alternancias += '|';
                        }
                    }
                    rango = false;
                }
                else
                {
                    alternancias += conjunto[i];
                    if (i < conjunto.Length - 1 && conjunto[i + 1] != '-')
                    {
                        alternancias += '|';
                    }
                }
            }
            return alternancias;
        }

        private void button1_Click(object sender, EventArgs e)
        { 
            string expresionInfija = textBox1.Text;
            string expresionSinCorchetes = ProcesarCorchetes(expresionInfija);
            string expresionConConcatenacion = AgregarConcatenacion(expresionSinCorchetes);
            textBox1.Text = expresionConConcatenacion;
            string expresionPostfija = ConvertirAPostfija(expresionConConcatenacion);
            textBox2.Text = expresionPostfija;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string expresionRegular = textBox2.Text;
            int contadorEpsilon, contEst, contTrans;
            if (!string.IsNullOrWhiteSpace(expresionRegular))
            {
                // Construir el autómata a partir de la expresión regular
                auto = Automata.FromExpresionRegular(expresionRegular);
                MostrarTablaTransicion();
                contadorEpsilon=auto.ContarTransicionesEpsilon();
                contEst=auto.ObtenerNumeroTotalEstados();
                contTrans=auto.ObtenerNumeroTotalTransiciones();
                textBox3.Text=contadorEpsilon.ToString();
                textBox4.Text=contEst.ToString();
                textBox5.Text=contTrans.ToString();
            }
            else
            {
                MessageBox.Show("Por favor, ingresa una expresión regular válida.");
            }
        }
        private void MostrarTablaTransicion()
        {
            if (auto == null)
            {
                MessageBox.Show("Primero debes construir el autómata.");
                return;
            }

            // Limpiar DataGridView
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            // Añadir columnas al DataGridView
            dataGridView1.Columns.Add("Estado", "Estado");
            dataGridView1.Columns.Add("Transiciones", "Transiciones");

            // Recorrer cada estado del autómata
            foreach (var estado in ObtenerEstados(auto.EstadoInicial))
            {
                StringBuilder transiciones = new StringBuilder();

                // Obtener las transiciones salientes del estado actual
                foreach (var transicion in estado.Transiciones)
                {
                    transiciones.Append($"({transicion.Simbolo}, {transicion.EstadoDestino.id}) ");
                }

                // Agregar fila al DataGridView
                dataGridView1.Rows.Add(estado.id, transiciones.ToString());
            }
        }
        private IEnumerable<Automata.Estado> ObtenerEstados(Automata.Estado estado)
        {
            var estadosVisitados = new HashSet<Automata.Estado>();
            var estadosPorVisitar = new Stack<Automata.Estado>();
            estadosPorVisitar.Push(estado);

            while (estadosPorVisitar.Count > 0)
            {
                var estadoActual = estadosPorVisitar.Pop();
                if (!estadosVisitados.Contains(estadoActual))
                {
                    yield return estadoActual;
                    estadosVisitados.Add(estadoActual);
                    foreach (var transicion in estadoActual.Transiciones)
                    {
                        estadosPorVisitar.Push(transicion.EstadoDestino);
                    }
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            afd = Automata.ConvertToDFA(auto);
            ConstruirTablaTransiciones(afd);
        }

        private void ConstruirTablaTransiciones(Automata afd)
        {
            if (afd == null)
            {
                MessageBox.Show("Primero debes construir el autómata.");
                return;
            }

            // Limpiar DataGridView
            dataGridView2.Rows.Clear();
            dataGridView2.Columns.Clear();

            // Añadir columnas al DataGridView
            dataGridView2.Columns.Add("Estado", "Estado");

            // Obtener el alfabeto del autómata
            var alfabeto = Automata.GetAlphabet(afd);

            // Añadir columnas para cada símbolo del alfabeto
            foreach (var simbolo in alfabeto)
            {
                dataGridView2.Columns.Add(simbolo.ToString(), simbolo.ToString());
            }

            // Mapear estados numéricos a letras
            Dictionary<int, char> estadoMap = new Dictionary<int, char>();
            int estadoCount = 65; // ASCII de 'A'

            // Recorrer cada estado del autómata
            foreach (var estado in ObtenerEstadosAFD(afd.EstadoInicial))
            {
                estadoMap.Add(estado.id, (char)estadoCount);
                estadoCount++;
            }

            // Recorrer cada estado del autómata
            foreach (var estado in ObtenerEstadosAFD(afd.EstadoInicial))
            {
                // Crear una fila para el estado actual
                var row = new DataGridViewRow();
                row.CreateCells(dataGridView2);
                row.Cells[0].Value = estadoMap[estado.id]; // Mostrar la letra en lugar del número

                // Obtener las transiciones salientes del estado actual
                foreach (var transicion in estado.Transiciones)
                {
                    var columna = alfabeto.ToList().IndexOf(transicion.Simbolo) + 1; // La columna comienza en 1, la primera columna es para el estado
                    row.Cells[columna].Value = estadoMap[transicion.EstadoDestino.id]; // Mostrar la letra en lugar del número
                }

                // Agregar la fila al DataGridView
                dataGridView2.Rows.Add(row);
            }
        }

        private IEnumerable<Automata.Estado> ObtenerEstadosAFD(Automata.Estado estado)
        {
            var estadosVisitados = new HashSet<Automata.Estado>();
            var estadosPorVisitar = new Stack<Automata.Estado>();
            estadosPorVisitar.Push(estado);

            while (estadosPorVisitar.Count > 0)
            {
                var estadoActual = estadosPorVisitar.Pop();
                if (!estadosVisitados.Contains(estadoActual))
                {
                    yield return estadoActual;
                    estadosVisitados.Add(estadoActual);
                    foreach (var transicion in estadoActual.Transiciones)
                    {
                        estadosPorVisitar.Push(transicion.EstadoDestino);
                    }
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (textBox6.Text == "")
            {
                MessageBox.Show("Ingrese cadena por favor");
                return;
            }
            string cadena=textBox6.Text;
            bool validar = afd.ValidarCadena(cadena);
            if (validar == true)
            {
                MessageBox.Show("Cadena Valida");
            }
            else
            {
                MessageBox.Show("Cadena no valida");
            }
        }

        private void ClasificarTokens()
        {
            Automata autoid = null, autonum = null, idafd = null, numafd = null;
            string id = textBox7.Text;
            string num = textBox8.Text;
            id = ProcesarCorchetes(id);
            id = AgregarConcatenacion(id);
            id = ConvertirAPostfija(id);
            num = ProcesarCorchetes(num);
            num = AgregarConcatenacion(num);
            num = ConvertirAPostfija(num);
            if (!string.IsNullOrWhiteSpace(id))
            {
                autoid = Automata.FromExpresionRegular(id);
            }
            if (!string.IsNullOrWhiteSpace(num))
            {
                autonum = Automata.FromExpresionRegular(num);
            }
            idafd = Automata.ConvertToDFA(autoid);
            numafd = Automata.ConvertToDFA(autonum);
            string[] cadenas = richTextBox1.Text.Split(new char[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            List<(string, string)> resultados = new List<(string, string)>();
            foreach (string cadena in cadenas)
            {
                if (palabras.Contains(cadena))
                {
                    resultados.Add((cadena, cadena));
                }
                else if (simbolos.Contains(cadena))
                {
                    resultados.Add((cadena, cadena));
                }
                else if (idafd.ValidarCadena(cadena))
                {
                    resultados.Add((cadena, "identificador"));
                }
                else if (numafd.ValidarCadena(cadena))
                {
                    resultados.Add((cadena, "numero"));
                }
                else
                {
                    resultados.Add((cadena, "error"));
                }
            }
            dataGridView3.Rows.Clear();
            foreach (var resultado in resultados)
            {
                dataGridView3.Rows.Add(resultado.Item1, resultado.Item2);
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            ClasificarTokens();
        }

        private int GetColumnIndex(string terminal)
        {
            switch (terminal)
            {
                case "if":
                    return 0;
                case "then":
                    return 1;
                case "end":
                    return 2;
                case "else":
                    return 3;
                case "repeat":
                    return 4;
                case "until":
                    return 5;
                case "identificador":
                    return 6;
                case ":=":
                    return 7;
                case "read":
                    return 8;
                case "write":
                    return 9;
                case "<":
                    return 10;
                case ">":
                    return 11;
                case "=":
                    return 12;
                case "+":
                    return 13;
                case "-":
                    return 14;
                case "*":
                    return 15;
                case "/":
                    return 16;
                case "(":
                    return 17;
                case ")":
                    return 18;
                case "numero":
                    return 19;
                case ";":
                    return 20;
                case "$":
                    return 21;
                default:
                    return -1;
            }
        }

        private void CalcularTablaM()
        {
            // Conjuntos Primeros y Siguientes
            Dictionary<string, HashSet<string>> primeros = new Dictionary<string, HashSet<string>>();
            Dictionary<string, HashSet<string>> siguientes = new Dictionary<string, HashSet<string>>();

            // Conjuntos Primeros
            primeros[";"] = new HashSet<string> { ";" };
            primeros["if"] = new HashSet<string> { "if" };
            primeros["end"] = new HashSet<string> { "end" };
            primeros["else"] = new HashSet<string> { "else" };
            primeros["repeat"] = new HashSet<string> { "repeat" };
            primeros["identificador"] = new HashSet<string> { "identificador" };
            primeros["read"] = new HashSet<string> { "read" };
            primeros["write"] = new HashSet<string> { "write" };
            primeros["<"] = new HashSet<string> { "<" };
            primeros[">"] = new HashSet<string> { ">" };
            primeros["="] = new HashSet<string> { "=" };
            primeros["+"] = new HashSet<string> { "+" };
            primeros["-"] = new HashSet<string> { "-" };
            primeros["*"] = new HashSet<string> { "*" };
            primeros["/"] = new HashSet<string> { "/" };
            primeros["("] = new HashSet<string> { "(" };
            primeros["numero"] = new HashSet<string> { "numero" };
            primeros["programa"] = new HashSet<string> { "if", "repeat", "identificador", "read", "write" };
            primeros["secuencia-sent"] = new HashSet<string> { "if", "repeat", "identificador", "read", "write" };
            primeros["secuencia-sent'"] = new HashSet<string> { ";", "ε" };
            primeros["sentencia"] = new HashSet<string> { "if", "repeat", "identificador", "read", "write" };
            primeros["sent-if"] = new HashSet<string> { "if" };
            primeros["sent-if'"] = new HashSet<string> { "end", "else" };
            primeros["sent-repeat"] = new HashSet<string> { "repeat" };
            primeros["sent-assign"] = new HashSet<string> { "identificador" };
            primeros["sent-read"] = new HashSet<string> { "read" };
            primeros["sent-write"] = new HashSet<string> { "write" };
            primeros["exp"] = new HashSet<string> { "(", "numero", "identificador" };
            primeros["exp'"] = new HashSet<string> { "<", ">", "=", "ε" };
            primeros["op-comp"] = new HashSet<string> { "<", ">", "=" };
            primeros["exp-simple"] = new HashSet<string> { "(", "numero", "identificador" };
            primeros["exp-simple'"] = new HashSet<string> { "+", "-", "ε" };
            primeros["opsuma"] = new HashSet<string> { "+", "-" };
            primeros["term"] = new HashSet<string> { "(", "numero", "identificador" };
            primeros["term'"] = new HashSet<string> { "*", "/", "ε" };
            primeros["opmult"] = new HashSet<string> { "*", "/" };
            primeros["factor"] = new HashSet<string> { "(", "numero", "identificador" };

            // Conjuntos Siguientes
            siguientes["programa"] = new HashSet<string> { "$" };
            siguientes["secuencia-sent"] = new HashSet<string> { "$", "end", "else", "until" };
            siguientes["secuencia-sent'"] = new HashSet<string> { "$", "end", "else", "until" };
            siguientes["sentencia"] = new HashSet<string> { ";", "$", "end", "else", "until" };
            siguientes["sent-if"] = new HashSet<string> { ";", "$", "end", "else", "until" };
            siguientes["sent-if'"] = new HashSet<string> { ";", "$", "end", "else", "until" };
            siguientes["sent-repeat"] = new HashSet<string> { ";", "$", "end", "else", "until" };
            siguientes["sent-assign"] = new HashSet<string> { ";", "$", "end", "else", "until" };
            siguientes["sent-read"] = new HashSet<string> { ";", "$", "end", "else", "until" };
            siguientes["sent-write"] = new HashSet<string> { ";", "$", "end", "else", "until" };
            siguientes["exp"] = new HashSet<string> { ";", "$", "end", "else", "until", ")", "then" };
            siguientes["exp'"] = new HashSet<string> { ";", "$", "end", "else", "until", ")", "then" };
            siguientes["op-comp"] = new HashSet<string> { "(", "numero", "identificador" };
            siguientes["exp-simple"] = new HashSet<string> { "<", ">", "=", ";", "$", "end", "else", "until", ")", "then" };
            siguientes["exp-simple'"] = new HashSet<string> { "<", ">", "=", ";", "$", "end", "else", "until", ")", "then" };
            siguientes["opsuma"] = new HashSet<string> { "(", "numero", "identificador" };
            siguientes["term"] = new HashSet<string> { "+", "-", "*", "/", "<", ">", "=", ";", "$", "end", "else", "until", ")" };
            siguientes["term'"] = new HashSet<string> { "+", "-", "<", ">", "=", ";", "$", "end", "else", "until", ")", "then" };
            siguientes["opmult"] = new HashSet<string> { "(", "numero", "identificador" };
            siguientes["factor"] = new HashSet<string> { "*", "/", "+", "-", "<", ">", "=", ";", "$", "end", "else", "until" };

            // Calcular la tabla M

            // Regla: programa -> secuencia-sent
            foreach (var terminal in primeros["secuencia-sent"])
            {
                tablaM[0, GetColumnIndex(terminal)] = "programa -> secuencia-sent";
            }

            // Regla: secuencia-sent -> sentencia secuencia-sent'
            foreach (var terminal in primeros["sentencia"])
            {
                tablaM[1, GetColumnIndex(terminal)] = "secuencia-sent -> sentencia secuencia-sent'";
            }

            // Regla: secuencia-sent' -> ; sentencia secuencia-sent | ε
            foreach (var terminal in primeros[";"])
            {
                tablaM[2, GetColumnIndex(terminal)] = "secuencia-sent' -> ; sentencia secuencia-sent'";
            }
            foreach (var siguiente in siguientes["secuencia-sent'"])
            {
                if (siguiente != "ε")
                    tablaM[2, GetColumnIndex(siguiente)] = "secuencia-sent' -> ε";
            }

            // Reglas para sentencia
            foreach(var terminal in primeros["sent-if"])
            {
                tablaM[3, GetColumnIndex(terminal)] = "sentencia -> sent-if";
            }
            foreach (var terminal in primeros["sent-repeat"])
            {
                tablaM[3, GetColumnIndex(terminal)] = "sentencia -> sent-repeat";
            }
            foreach (var terminal in primeros["sent-assign"])
            {
                tablaM[3, GetColumnIndex(terminal)] = "sentencia -> sent-assign";
            }
            foreach (var terminal in primeros["sent-read"])
            {
                tablaM[3, GetColumnIndex(terminal)] = "sentencia -> sent-read";
            }
            foreach (var terminal in primeros["sent-write"])
            {
                tablaM[3, GetColumnIndex(terminal)] = "sentencia -> sent-write";
            }
            // Regla: sent-if -> if exp then secuencia-sent sent-if'
            foreach (var terminal in primeros["if"])
            {
                tablaM[4, GetColumnIndex(terminal)] = "sent-if -> if exp then secuencia-sent sent-if'";
            }
            //Regla : sent-if' -> end | else secuencia-sent end
            foreach (var terminal in primeros["end"])
            {
                tablaM[5, GetColumnIndex(terminal)] = "sent-if' -> end ";
            }
            foreach (var terminal in primeros["else"])
            {
                tablaM[5, GetColumnIndex(terminal)] = "sent-if' -> else secuencia-sent end";
            }
            // Regla: sent-repeat -> repeat secuencia-sent until exp
            foreach (var terminal in primeros["repeat"])
            {
                tablaM[6, GetColumnIndex(terminal)] = "sent-repeat -> repeat secuencia-sent until exp";
            }

            // Regla: sent-assign -> identificador := exp
            foreach (var terminal in primeros["identificador"])
            {
                tablaM[7, GetColumnIndex(terminal)] = "sent-assign -> identificador := exp";
            }

            // Regla: sent-read -> read identificador
            foreach (var terminal in primeros["read"])
            {
                tablaM[8, GetColumnIndex(terminal)] = "sent-read -> read identificador";
            }

            // Regla: sent-write -> write exp
            foreach (var terminal in primeros["write"])
            {
                tablaM[9, GetColumnIndex(terminal)] = "sent-write -> write exp";
            }

            // Reglas para exp

            // Regla: exp -> exp-simple exp'
            foreach (var terminal in primeros["exp-simple"])
            {
                tablaM[10, GetColumnIndex(terminal)] = "exp -> exp-simple exp'";
            }

            // Regla: exp' -> op-comp exp-simple | ε
            foreach (var terminal in primeros["op-comp"])
            {
                tablaM[11, GetColumnIndex(terminal)] = "exp' -> op-comp exp-simple";
            }
            foreach (var siguiente in siguientes["exp'"])
            {
                if (siguiente != "ε")
                    tablaM[11, GetColumnIndex(siguiente)] = "exp' -> ε";
            }
            //Regla: op-comp -> < | > | =
            foreach (var terminal in primeros["<"])
            {
                tablaM[12, GetColumnIndex(terminal)] = "op-comp -> <";
            }
            foreach (var terminal in primeros[">"])
            {
                tablaM[12, GetColumnIndex(terminal)] = "op-comp -> >";
            }
            foreach (var terminal in primeros["="])
            {
                tablaM[12, GetColumnIndex(terminal)] = "op-comp -> =";
            }
            // Reglas para exp-simple

            // Regla: exp-simple -> term exp-simple'
            foreach (var terminal in primeros["term"])
            {
                tablaM[13, GetColumnIndex(terminal)] = "exp-simple -> term exp-simple'";
            }

            // Regla: exp-simple' -> opsuma term exp-simple' | ε
            foreach (var terminal in primeros["opsuma"])
            {
                tablaM[14, GetColumnIndex(terminal)] = "exp-simple' -> opsuma term exp-simple'";
            }
            foreach (var siguiente in siguientes["exp-simple'"])
            {
                if (siguiente != "ε")
                    tablaM[14, GetColumnIndex(siguiente)] = "exp-simple' -> ε";
            }
            //Regla: opsuma -> + | -
            foreach (var terminal in primeros["+"])
            {
                tablaM[15, GetColumnIndex(terminal)] = "opsuma -> +";
            }
            foreach (var terminal in primeros["-"])
            {
                tablaM[15, GetColumnIndex(terminal)] = "opsuma -> -";
            }
            // Reglas para term

            // Regla: term -> factor term'
            foreach (var terminal in primeros["factor"])
            {
                tablaM[16, GetColumnIndex(terminal)] = "term -> factor term'";
            }

            // Regla: term' -> opmult factor term' | ε
            foreach (var terminal in primeros["opmult"])
            {
                tablaM[17, GetColumnIndex(terminal)] = "term' -> opmult factor term'";
            }
            foreach (var siguiente in siguientes["term'"])
            {
                if (siguiente != "ε")
                    tablaM[17, GetColumnIndex(siguiente)] = "term' -> ε";
            }
            //Regla: opmult -> * | /
            foreach (var terminal in primeros["*"])
            {
                tablaM[18, GetColumnIndex(terminal)] = "opmult -> *";
            }
            foreach (var terminal in primeros["/"])
            {
                tablaM[18, GetColumnIndex(terminal)] = "opmult -> /";
            }
            // Reglas para factor

            // Regla: factor -> ( exp ) | numero | identificador
            foreach (var terminal in primeros["("])
            {
                tablaM[19, GetColumnIndex(terminal)] = "factor -> ( exp )";
            }
            foreach (var terminal in primeros["numero"])
            {
                tablaM[19, GetColumnIndex(terminal)] = "factor -> numero";
            }
            foreach (var terminal in primeros["identificador"])
            {
                tablaM[19, GetColumnIndex(terminal)] = "factor -> identificador";
            }
        }


        private void MostrarTablaM()
        {
            // Configurar el DataGridView para mostrar la tabla M
            dataGridView4.ColumnCount = 22;
            dataGridView4.RowCount = 20;

            // Configurar los encabezados de las columnas
            dataGridView4.Columns[0].HeaderText = "if";
            dataGridView4.Columns[1].HeaderText = "then";
            dataGridView4.Columns[2].HeaderText = "end";
            dataGridView4.Columns[3].HeaderText = "else";
            dataGridView4.Columns[4].HeaderText = "repeat";
            dataGridView4.Columns[5].HeaderText = "until";
            dataGridView4.Columns[6].HeaderText = "identificador";
            dataGridView4.Columns[7].HeaderText = ":=";
            dataGridView4.Columns[8].HeaderText = "read";
            dataGridView4.Columns[9].HeaderText = "write";
            dataGridView4.Columns[10].HeaderText = "<";
            dataGridView4.Columns[11].HeaderText = ">";
            dataGridView4.Columns[12].HeaderText = "=";
            dataGridView4.Columns[13].HeaderText = "+";
            dataGridView4.Columns[14].HeaderText = "-";
            dataGridView4.Columns[15].HeaderText = "*";
            dataGridView4.Columns[16].HeaderText = "/";
            dataGridView4.Columns[17].HeaderText = "(";
            dataGridView4.Columns[19].HeaderText = ")";
            dataGridView4.Columns[19].HeaderText = "numero";
            dataGridView4.Columns[20].HeaderText = ";";
            dataGridView4.Columns[21].HeaderText = "$";
            // Configurar los encabezados de las filas
            dataGridView4.Rows[0].HeaderCell.Value = "programa";
            dataGridView4.Rows[1].HeaderCell.Value = "secuencia-sent";
            dataGridView4.Rows[2].HeaderCell.Value = "secuencia-sent'";
            dataGridView4.Rows[3].HeaderCell.Value = "sentencia";
            dataGridView4.Rows[4].HeaderCell.Value = "sent-if";
            dataGridView4.Rows[5].HeaderCell.Value = "sent-if'";
            dataGridView4.Rows[6].HeaderCell.Value = "sent-repeat";
            dataGridView4.Rows[7].HeaderCell.Value = "sent-assign";
            dataGridView4.Rows[8].HeaderCell.Value = "sent-read";
            dataGridView4.Rows[9].HeaderCell.Value = "sent-write";
            dataGridView4.Rows[10].HeaderCell.Value = "exp";
            dataGridView4.Rows[11].HeaderCell.Value = "exp'";
            dataGridView4.Rows[12].HeaderCell.Value = "op-comp";
            dataGridView4.Rows[13].HeaderCell.Value = "exp-simple";
            dataGridView4.Rows[14].HeaderCell.Value = "exp-simple'";
            dataGridView4.Rows[15].HeaderCell.Value = "opsuma";
            dataGridView4.Rows[16].HeaderCell.Value = "term";
            dataGridView4.Rows[17].HeaderCell.Value = "term'";
            dataGridView4.Rows[18].HeaderCell.Value = "opmult";
            dataGridView4.Rows[19].HeaderCell.Value = "factor";
            // Llenar el DataGridView con la tabla M
            for (int i = 0; i < 20; i++)
            {
                for (int j = 0; j < 22; j++)
                {
                    dataGridView4.Rows[i].Cells[j].Value = tablaM[i, j];
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            // Calcular la tabla M
            CalcularTablaM();

            // Mostrar la tabla M en el DataGridView
            MostrarTablaM();
        }

        private void ClasificarTokensLexico()
        {
            Automata autoid = null, autonum = null, idafd = null, numafd = null;
            string id = textBox7.Text;
            string num = textBox8.Text;
            id = ProcesarCorchetes(id);
            id = AgregarConcatenacion(id);
            id = ConvertirAPostfija(id);
            num = ProcesarCorchetes(num);
            num = AgregarConcatenacion(num);
            num = ConvertirAPostfija(num);
            if (!string.IsNullOrWhiteSpace(id))
            {
                autoid = Automata.FromExpresionRegular(id);
            }
            if (!string.IsNullOrWhiteSpace(num))
            {
                autonum = Automata.FromExpresionRegular(num);
            }
            idafd = Automata.ConvertToDFA(autoid);
            numafd = Automata.ConvertToDFA(autonum);

            string[] lineas = richTextBox1.Lines;
            List<(string, string)> resultados = new List<(string, string)>();

            for (int i = 0; i < lineas.Length; i++)
            {
                string[] cadenas = lineas[i].Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string cadena in cadenas)
                {
                    if (palabras.Contains(cadena) || simbolos.Contains(cadena))
                    {
                        resultados.Add((cadena, cadena));
                    }
                    else if (idafd.ValidarCadena(cadena))
                    {
                        resultados.Add((cadena, "identificador"));
                    }
                    else if (numafd.ValidarCadena(cadena))
                    {
                        resultados.Add((cadena, "numero"));
                    }
                    else
                    {
                        richTextBox2.AppendText($"Linea {i + 1}, {cadena} no se reconoce\n");
                    }
                }
            }
        }

        private string ObtenerTerminal(string token)
        {
            if (palabras.Contains(token) || simbolos.Contains(token))
            {
                return token;
            }
            else if (EsIdentificador(token))
            {
                return "identificador";
            }
            else if (EsNumero(token))
            {
                return "numero";
            }
            else if (token == "$")
            {
                return "$";
            }
            else
            {
                return null;
            }
        }

        private bool EsIdentificador(string token)
        {
            string id = textBox7.Text;
            id = ProcesarCorchetes(id);
            id = AgregarConcatenacion(id);
            id = ConvertirAPostfija(id);
            Automata autoid = Automata.FromExpresionRegular(id);
            Automata idafd = Automata.ConvertToDFA(autoid);
            return idafd.ValidarCadena(token);
        }

        private bool EsNumero(string token)
        {
            string num = textBox8.Text;
            num = ProcesarCorchetes(num);
            num = AgregarConcatenacion(num);
            num = ConvertirAPostfija(num);
            Automata autonum = Automata.FromExpresionRegular(num);
            Automata numafd = Automata.ConvertToDFA(autonum);
            return numafd.ValidarCadena(token);
        }
        private int GetRowIndex(string simbolo)
        {
            // Lógica para obtener el índice de fila en la tabla M
            // Aquí puedes personalizar según tus necesidades
            switch (simbolo)
            {
                case "programa":
                    return 0;
                case "secuencia-sent":
                    return 1;
                case "secuencia-sent'":
                    return 2;
                case "sentencia":
                    return 3;
                case "sent-if":
                    return 4;
                case "sent-if'":
                    return 5;
                case "sent-repeat":
                    return 6;
                case "sent-assign":
                    return 7;
                case "sent-read":
                    return 8;
                case "sent-write":
                    return 9;
                case "exp":
                    return 10;
                case "exp'":
                    return 11;
                case "op-comp":
                    return 12;
                case "exp-simple":
                    return 13;
                case "exp-simple'":
                    return 14;
                case "opsuma":
                    return 15;
                case "term":
                    return 16;
                case "term'":
                    return 17;
                case "opmult":
                    return 18;
                case "factor":
                    return 19;
                default:
                    return -1; // Símbolo no reconocido
            }
        }

        private bool EsTerminal(string simbolo)
        {
            if (simbolo == "if" || simbolo == "then" || simbolo == "end"  || simbolo == "else" || simbolo == "repeat" || simbolo == "identificador" || simbolo == "until" || simbolo == "identificador" || simbolo == ":=" || simbolo == "read" || simbolo == "write" || simbolo == "<" || simbolo == ">" || simbolo == "=" || simbolo == "+" || simbolo == "-" || simbolo == "*" || simbolo == "/" || simbolo == "(" || simbolo == ")" || simbolo == "numero" || simbolo == ";")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void AnalizarCadena(string[] cadena)
        {
            pila.Clear();
            pila.Push("$");
            pila.Push("programa");

            treeView1.Nodes.Clear(); // Limpiar nodos previos en el TreeView
            TreeNode rootNode = new TreeNode("programa");
            treeView1.Nodes.Add(rootNode);

            Stack<TreeNode> nodeStack = new Stack<TreeNode>();
            nodeStack.Push(rootNode);

            int ip = 0;

            while (pila.Count > 0)
            {
                string X = pila.Peek();
                if (X == "$")
                {
                    break;
                }
                string a = (ip < cadena.Length) ? ObtenerTerminal(cadena[ip]) : "$";

                if (X == a)
                {
                    pila.Pop();
                    ip++;
                    nodeStack.Pop();
                }
                else if (EsTerminal(X))
                {
                    MessageBox.Show("Error sintáctico en la posición " + ip + " de la cadena.");
                    return;
                }
                else if (tablaM[GetRowIndex(X), GetColumnIndex(a)] == null || tablaM[GetRowIndex(X), GetColumnIndex(a)] == "")
                {
                    MessageBox.Show("Error sintáctico en la posición " + ip + " de la cadena.");
                    return;
                }
                else
                {
                    string produccion = tablaM[GetRowIndex(X), GetColumnIndex(a)];
                    string[] partesProduccion = produccion.Split(new string[] { "->" }, StringSplitOptions.None);
                    if (partesProduccion.Length < 2)
                    {
                        MessageBox.Show("Formato de producción inválido: " + produccion);
                        return;
                    }
                    string ladoDerecho = partesProduccion[1].Trim();
                    string[] simbolos = ladoDerecho.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    pila.Pop();

                    // Buscar el nodo más reciente que corresponde a la variable X
                    TreeNode currentNode = FindMostRecentNode(nodeStack, X);
                    if (currentNode == null)
                    {
                        MessageBox.Show("No se encontró el nodo correspondiente a " + X);
                        return;
                    }

                    // Sacar el nodo actual del stack
                    nodeStack.Pop();

                    // Añadir cada símbolo como un nodo separado
                    for (int i = simbolos.Length - 1; i >= 0; i--)
                    {
                        TreeNode newNode = new TreeNode(simbolos[i]);
                        currentNode.Nodes.Add(newNode);

                        // Solo agregar a la pila si no es "ε"
                        if (simbolos[i] != "ε")
                        {
                            pila.Push(simbolos[i]);
                            nodeStack.Push(newNode);
                        }
                    }

                }
            }

            // Invertir los nodos del árbol
            InvertirTreeView(treeView1.Nodes);
            treeView1.ExpandAll();
            MessageBox.Show("Cadena sintácticamente válida.");
        }

        // Función auxiliar para encontrar el nodo más reciente por su nombre en la pila
        private TreeNode FindMostRecentNode(Stack<TreeNode> nodeStack, string name)
        {
            foreach (TreeNode node in nodeStack)
            {
                if (node.Text == name)
                {
                    return node;
                }
            }
            return null;
        }

        // Función auxiliar para invertir los nodos del TreeView
        private void InvertirTreeView(TreeNodeCollection nodes)
        {
            for (int i = 0; i < nodes.Count; i++)
            {
                TreeNode node = nodes[i];
                InvertirTreeView(node.Nodes); // Invertir recursivamente los hijos
            }

            // Invertir los nodos en el nivel actual
            InvertirNodos(nodes);
        }

        private void InvertirNodos(TreeNodeCollection nodes)
        {
            int count = nodes.Count;
            if (count <= 1) return;

            // Crear una lista temporal para almacenar los nodos
            List<TreeNode> tempNodes = new List<TreeNode>();

            // Copiar nodos a la lista temporal
            foreach (TreeNode node in nodes)
            {
                tempNodes.Add(node);
            }

            // Limpiar la colección original de nodos
            nodes.Clear();

            // Agregar los nodos de la lista temporal en orden inverso
            for (int i = tempNodes.Count - 1; i >= 0; i--)
            {
                nodes.Add(tempNodes[i]);
            }
        }



        private void button7_Click(object sender, EventArgs e)
        {
            string[] cadenas = richTextBox1.Text.Split(new char[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

            // Convierte el arreglo en una lista
            var listaCadenas = cadenas.ToList();

            // Agrega el símbolo "$" al final de la lista
            listaCadenas.Add("$");

            // Convierte la lista de nuevo en un arreglo
            cadenas = listaCadenas.ToArray();
            //treeView1.Nodes.Clear();
            richTextBox2.Clear();
            ClasificarTokensLexico();
            if (richTextBox2.Text == "")
            {
                CalcularTablaM();
                //MostrarTablaM();
                AnalizarCadena(cadenas);
            }
            else
            {
                MessageBox.Show("Hay errores lexicos por favor corrijalos");
            }
        }
    }
}