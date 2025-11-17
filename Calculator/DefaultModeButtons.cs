using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    internal class DefaultModeButtons : BaseModeButtons
    {
        protected override string[,] Symbols => new string[,]
        {
            { "%", "CE", "C", "⌫"},
            { "¹/x", "x²", "²√x", "÷"},
            { "7", "8", "9", "×"},
            { "4", "5", "6", "-"},
            { "1", "2", "3", "+"},
            { "+/-", "0", ",", "="}
        };

        public DefaultModeButtons(ButtonHandler buttonHandler)
        {
            _buttons = base.CreateButtons(Symbols, RowCount, ColCount, buttonHandler);
        }
    }
}
