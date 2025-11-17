using System.Windows;
using System.Windows.Controls;

namespace Calculator
{
    internal class ModeButtons
    {
        private readonly string[,] _defaultCalculatorSymbols =
        {
            { "%", "CE", "C", "⌫"},
            { "¹/x", "x²", "²√x", "÷"},
            { "7", "8", "9", "×"},
            { "4", "5", "6", "-"},
            { "1", "2", "3", "+"},
            { "+/-", "0", ",", "="}
        };

        private readonly string[,] _engineeringCalculatorSymbols =
        {
            { "2nd", "π", "e", "C", "⌫" },
            { "x²", "¹/x", "|x|", "exp", "mod" },
            { "√x", "(", ")", "n!", "÷" },
            {  "x^y", "7", "8", "9", "×" },
            { "10^x", "4", "5", "6", "-" },
            { "log", "1", "2", "3", "+" },
            { "ln", "+/-", "0", ",", "=" }
        };

        private readonly string[] _additionalEngineeringSymbols =
        {
            "Тригонометрия", "Функции"
        };

        private readonly Button[,] _defaultButtons;
        private readonly Button[,] _engineeringButtons;

        private readonly Button[,] _additionalEngineeringButtons;

        private readonly int _rowDefaultButton;
        private readonly int _colDefaultButton;

        private readonly int _rowEngineeringButton;
        private readonly int _colEngineeringButton;

        public Button[,] CurrentButtons
        {
            get
            {
                switch (CurrentMode)
                {
                    case ModeCalulator.Default:
                        return _defaultButtons;

                    case ModeCalulator.Engineering:
                        return _engineeringButtons;

                    default:
                        return _defaultButtons;
                }
            }
        }

        //public Button[,] AdditionalButtons
        //{
        //    get
        //    {
        //        switch (CurrentMode)
        //        {
        //            case ModeCalulator.Default:
        //        }    
        //    }
        //}

        public ModeCalulator CurrentMode { get; set; }
        public int RowButton
        {
            get
            {
                return CurrentMode == ModeCalulator.Default ? _rowDefaultButton : _rowEngineeringButton;
            }
        }
        public int ColumnButton
        {
            get
            {
                return CurrentMode == ModeCalulator.Default ? _colDefaultButton : _colEngineeringButton;
            }
        }

        public ModeButtons()
        {
            _rowDefaultButton = _defaultCalculatorSymbols.GetUpperBound(0) + 1;
            _colDefaultButton = _defaultCalculatorSymbols.Length / _rowDefaultButton;

            _rowEngineeringButton = _engineeringCalculatorSymbols.GetUpperBound(0) + 1;
            _colEngineeringButton = _engineeringCalculatorSymbols.Length / _rowEngineeringButton;

            _defaultButtons = CreateButtons(_defaultCalculatorSymbols, _rowDefaultButton, _colDefaultButton);
            _engineeringButtons = CreateButtons(_engineeringCalculatorSymbols, _rowEngineeringButton, _colEngineeringButton);
            CurrentMode = ModeCalulator.Default;
        }

        private Button[,] CreateButtons(string[,] contents, int row, int col)
        {
            Button[,] result = new Button[row, col];

            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    string str = contents[i, j];

                    Button button = new Button();
                    button.Content = str;
                    string styleKey = str == "=" ? "buttonStyleYellow" : i == 0 || i == 1 || j + 1 == col ? "buttonStyleDarkness" : "buttonStyleLighter";

                    button.SetResourceReference(Button.StyleProperty, styleKey);
                    button.Template = (ControlTemplate)Application.Current.FindResource("btnTemplate");

                    result[i, j] = button;
                }
            }

            return result;
        }

        //private Button[] CreateAdditionalButtons(string[] contents)
        //{
        //    foreach ()
        //}
    }
}

public enum ModeCalulator
{
    Default,
    Engineering
};
