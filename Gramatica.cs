using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFdeC
{
    public class Gramatica
    {
        // Clase para el símbolo no terminal programa
        public class Programa
        {
            public object Value;

            // Método para derivar programa
            public void Derive()
            {
                // programa -> secuencia-sent
                var secuenciaSent = new SecuenciaSent();
                secuenciaSent.Derive();
                Value = secuenciaSent.Value;
            }
        }

        // Clase para el símbolo no terminal secuencia-sent
        public class SecuenciaSent
        {
            public object Value;

            // Método para derivar secuencia-sent
            public void Derive()
            {
                // secuencia-sent -> sentencia secuencia-sent'
                var sentencia = new Sentencia();
                sentencia.Derive();
                var secuenciaSentPrime = new SecuenciaSentPrime();
                secuenciaSentPrime.Derive();
                Value = $"{sentencia.Value} {secuenciaSentPrime.Value}";
            }
        }

        // Clase para el símbolo no terminal secuencia-sent'
        public class SecuenciaSentPrime
        {
            public object Value;

            // Método para derivar secuencia-sent'
            public void Derive()
            {
                // secuencia-sent' -> ; sentencia secuencia-sent | ε
                if (new Random().Next(2) == 0)
                {
                    Value = "ε";
                }
                else
                {
                    Value = ";";
                    var sentencia = new Sentencia();
                    sentencia.Derive();
                    var secuenciaSentPrime = new SecuenciaSentPrime();
                    secuenciaSentPrime.Derive();
                    Value = $"{Value} {sentencia.Value} {secuenciaSentPrime.Value}";
                }
            }
        }

        // Clase para el símbolo no terminal sentencia
        public class Sentencia
        {
            public object Value;

            // Método para derivar sentencia
            public void Derive()
            {
                // Sentencias posibles:
                // sent-if | sent-repeat | sent-assign | sent-read | sent-write
                // seleccionamos una al azar
                var random = new Random().Next(5);
                switch (random)
                {
                    case 0:
                        var sentIf = new SentIf();
                        sentIf.Derive();
                        Value = sentIf.Value;
                        break;
                    case 1:
                        var sentRepeat = new SentRepeat();
                        sentRepeat.Derive();
                        Value = sentRepeat.Value;
                        break;
                    case 2:
                        var sentAssign = new SentAssign();
                        sentAssign.Derive();
                        Value = sentAssign.Value;
                        break;
                    case 3:
                        var sentRead = new SentRead();
                        sentRead.Derive();
                        Value = sentRead.Value;
                        break;
                    case 4:
                        var sentWrite = new SentWrite();
                        sentWrite.Derive();
                        Value = sentWrite.Value;
                        break;
                }
            }
        }

        // Clase para el símbolo no terminal sent-if
        public class SentIf
        {
            public object Value;

            // Método para derivar sent-if
            public void Derive()
            {
                // sent-if -> if E then secuencia-sent sent-if'
                var e = new SentIf();
                e.Derive();
                var secuenciaSent = new SecuenciaSent();
                secuenciaSent.Derive();
                Value = $"if {e.Value} then {secuenciaSent.Value}";
            }
        }

        // Clase para el símbolo no terminal sent-repeat
        public class SentRepeat
        {
            public object Value;

            // Método para derivar sent-repeat
            public void Derive()
            {
                // sent-repeat -> repeat secuencia-sent until exp
                var secuenciaSent = new SecuenciaSent();
                secuenciaSent.Derive();
                var exp = new Exp();
                exp.Derive();
                Value = $"repeat {secuenciaSent.Value} until {exp.Value}";
            }
        }

        // Clase para el símbolo no terminal sent-assign
        public class SentAssign
        {
            public object Value;

            // Método para derivar sent-assign
            public void Derive()
            {
                // sent-assign -> identificador := exp
                var exp = new Exp();
                exp.Derive();
                Value = $"identificador := {exp.Value}";
            }
        }

        // Clase para el símbolo no terminal sent-read
        public class SentRead
        {
            public object Value;

            // Método para derivar sent-read
            public void Derive()
            {
                // sent-read -> read identificador
                Value = "read identificador";
            }
        }

        // Clase para el símbolo no terminal sent-write
        public class SentWrite
        {
            public object Value;

            // Método para derivar sent-write
            public void Derive()
            {
                // sent-write -> write exp
                var exp = new Exp();
                exp.Derive();
                Value = $"write {exp.Value}";
            }
        }

        // Clase para el símbolo no terminal exp
        public class Exp
        {
            public object Value;

            // Método para derivar exp
            public void Derive()
            {
                // exp -> exp-simple exp'
                var expSimple = new ExpSimple();
                expSimple.Derive();
                var expPrime = new ExpPrime();
                expPrime.Derive();
                Value = $"{expSimple.Value} {expPrime.Value}";
            }
        }

        // Clase para el símbolo no terminal exp'
        public class ExpPrime
        {
            public object Value;

            // Método para derivar exp'
            public void Derive()
            {
                // exp' -> op-comp exp-simple | ε
                if (new Random().Next(2) == 0)
                {
                    Value = "ε";
                }
                else
                {
                    var opComp = new OpComp();
                    opComp.Derive();
                    var expSimple = new ExpSimple();
                    expSimple.Derive();
                    Value = $"{opComp.Value} {expSimple.Value}";
                }
            }
        }

        // Clase para el símbolo no terminal op-comp
        public class OpComp
        {
            public object Value;

            // Método para derivar op-comp
            public void Derive()
            {
                // op-comp -> < | > | =
                var opciones = new List<string> { "<", ">", "=" };
                Value = opciones[new Random().Next(opciones.Count)];
            }
        }

        // Clase para el símbolo no terminal exp-simple
        public class ExpSimple
        {
            public object Value;

            // Método para derivar exp-simple
            public void Derive()
            {
                // exp-simple -> term exp-simple'
                var term = new Term();
                term.Derive();
                var expSimplePrime = new ExpSimplePrime();
                expSimplePrime.Derive();
                Value = $"{term.Value} {expSimplePrime.Value}";
            }
        }

        // Clase para el símbolo no terminal exp-simple'
        public class ExpSimplePrime
        {
            public object Value;

            // Método para derivar exp-simple'
            public void Derive()
            {
                // exp-simple' -> opsuma term exp-simple' | ε
                if (new Random().Next(2) == 0)
                {
                    Value = "ε";
                }
                else
                {
                    var opSuma = new OpSuma();
                    opSuma.Derive();
                    var term = new Term();
                    term.Derive();
                    var expSimplePrime = new ExpSimplePrime();
                    expSimplePrime.Derive();
                    Value = $"{opSuma.Value} {term.Value} {expSimplePrime.Value}";
                }
            }
        }

        // Clase para el símbolo no terminal opsuma
        public class OpSuma
        {
            public object Value;

            // Método para derivar opsuma
            public void Derive()
            {
                // opsuma -> + | -
                var opciones = new List<string> { "+", "-" };
                Value = opciones[new Random().Next(opciones.Count)];
            }
        }

        // Clase para el símbolo no terminal term
        public class Term
        {
            public object Value;

            // Método para derivar term
            public void Derive()
            {
                // term -> factor term'
                var factor = new Factor();
                factor.Derive();
                var termPrime = new TermPrime();
                termPrime.Derive();
                Value = $"{factor.Value} {termPrime.Value}";
            }
        }

        // Clase para el símbolo no terminal term'
        public class TermPrime
        {
            public object Value;

            // Método para derivar term'
            public void Derive()
            {
                // term' -> opmult factor term' | ε
                if (new Random().Next(2) == 0)
                {
                    Value = "ε";
                }
                else
                {
                    var opMult = new OpMult();
                    opMult.Derive();
                    var factor = new Factor();
                    factor.Derive();
                    var termPrime = new TermPrime();
                    termPrime.Derive();
                    Value = $"{opMult.Value} {factor.Value} {termPrime.Value}";
                }
            }
        }

        // Clase para el símbolo no terminal opmult
        public class OpMult
        {
            public object Value;

            // Método para derivar opmult
            public void Derive()
            {
                // opmult -> * | /
                var opciones = new List<string> { "*", "/" };
                Value = opciones[new Random().Next(opciones.Count)];
            }
        }

        // Clase para el símbolo no terminal factor
        public class Factor
        {
            public object Value;

            // Método para derivar factor
            public void Derive()
            {
                // Factor -> ( exp ) | numero | identificador
                var random = new Random().Next(3);
                switch (random)
                {
                    case 0:
                        var exp = new Exp();
                        exp.Derive();
                        Value = $"( {exp.Value} )";
                        break;
                    case 1:
                        Value = "numero";
                        break;
                    case 2:
                        Value = "identificador";
                        break;
                }
            }
        }
    }
}
