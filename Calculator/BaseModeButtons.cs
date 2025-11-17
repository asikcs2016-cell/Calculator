using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Calculator
{
    internal abstract class BaseModeButtons
    {
        protected abstract string[,] Symbols {  get; }
        protected List<List<Button>> _buttons = new List<List<Button>>(); 

        public int RowCount => Symbols.GetUpperBound(0) + 1;
        public int ColCount => Symbols.GetLength(1);

        public List<List<Button>> ButtonList { get => _buttons; }

        public virtual List<List<Button>> CreateButtons(string[,] contents, int row, int col, ButtonHandler buttonHandler)
        {
            List<List<Button>> result = new List<List<Button>>();

            for (int i = 0; i < row; i++)
            {
                List<Button> buttons = new List<Button>();

                for (int j = 0; j < col; j++)
                {
                    string str = contents[i, j];

                    Button button = new Button();
                    button.Content = str;
                    string styleKey = str == "=" ? "buttonStyleYellow" : i == 0 || i == 1 || j + 1 == col ? "buttonStyleDarkness" : "buttonStyleLighter";
                    button.Click += buttonHandler.Button_Click;

                    button.SetResourceReference(Button.StyleProperty, styleKey);
                    button.Template = (ControlTemplate)Application.Current.FindResource("btnTemplate");

                    buttons.Add(button);
                }
                result.Add(buttons);
            }

            return result;
        }
    }
}
