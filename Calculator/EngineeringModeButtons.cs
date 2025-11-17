using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace Calculator
{
    internal class EngineeringModeButtons : BaseModeButtons
    {
        protected override string[,] Symbols => new string[,]
        {
            { "2nd", "π", "e", "C", "⌫" },
            { "x²", "¹/x", "|x|", "exp", "mod" },
            { "√x", "(", ")", "n!", "÷" },
            {  "x^y", "7", "8", "9", "×" },
            { "10^x", "4", "5", "6", "-" },
            { "log", "1", "2", "3", "+" },
            { "ln", "+/-", "0", ",", "=" }
        };

        private Dictionary<string, string[,]> _additionalSymbols = new Dictionary<string, string[,]>()
        {
            {"Тригонометрия",
                new string[,]
                {
                    { "cos", "sin", "tan" },
                    { "sec", "csc", "cot"}
                }
            },

            {"Функция",
                new string[,]
                {
                    { "|x|", "floor", "ceil" },
                    { "rand", "→dms", "→deg"}
                }
            },
        };

        private Dictionary<bool, string[]> _twoNdSymbols = new Dictionary<bool, string[]>()
        {
            {true,
                new string[]
                { "x³", "\u221Bx", "√x", "2^x", "logyx", "e^x"}
            },

            {false,
                new string[]
               { "x²", "√x", "x^y", "10^x", "log", "ln"}
            },
        };

        private bool isTwoNdActivate = false;

        public EngineeringModeButtons(ButtonHandler buttonHandler)
        {
            List<Button> additionalButtons = CreateAdditionalButton(_additionalSymbols, buttonHandler);
            List<List<Button>> mainButtons = base.CreateButtons(Symbols, RowCount, ColCount, buttonHandler);
            Button b = mainButtons
                .SelectMany(list => list)
                .FirstOrDefault(x => x.Content.ToString() == "2nd");

            b.Click -= buttonHandler.Button_Click;
            b.Click += (sender, e) => TwoNdPressed(!isTwoNdActivate);
            _buttons.Add(additionalButtons);
            _buttons.AddRange(mainButtons);
            
        }

        private void TwoNdPressed (bool isPressed)
        {
            for (int i = 2; i < RowCount + 1; i++)
            {
                _buttons[i][0].Content = _twoNdSymbols[isPressed][i-2];
            }
            isTwoNdActivate = isPressed;
        }

        private List<Button> CreateAdditionalButton(Dictionary<string, string[,]> content, ButtonHandler buttonHandler)
        {
            List<Button> result = new List<Button>();

            foreach (KeyValuePair<string, string[,]> con in content)
            {
                Button button = new Button();
                button.Content = con.Key;
                button.Width = 100;
                button.Height = 20;
                button.SetResourceReference(Button.StyleProperty, "buttonStyleLighter");
                button.Template = (ControlTemplate)Application.Current.FindResource("btnTemplate");
                Popup popup = CreatePopup(con.Value, button, buttonHandler);
                button.Click += (sender, e) => popup.IsOpen = !popup.IsOpen;
                result.Add(button);
            }

            return result;
        }

        private Popup CreatePopup(string[,] contents, Button button, ButtonHandler buttonHandler)
        {
            Popup popup = new Popup()
            {
                PlacementTarget = button,
                Placement = PlacementMode.Bottom,
                StaysOpen = false,
            };

            Border popupBorder = new Border
            {
                BorderBrush = Brushes.Gray,
                BorderThickness = new Thickness(1),
                Padding = new Thickness(5),
            };
            popupBorder.SetResourceReference(Border.BackgroundProperty, "backgroundColor");

            StackPanel mainPanel = new StackPanel();
            Button[,] buttons = CreateButtons(contents);


            for (int i = 0; i < buttons.GetUpperBound(0) + 1; i++)
            {
                StackPanel buttonPanel = new StackPanel();
                buttonPanel.Orientation = Orientation.Horizontal;

                for (int j = 0; j < buttons.GetLength(1); j++)
                {
                    buttons[i, j].Click += buttonHandler.Button_Click;
                    buttonPanel.Children.Add(buttons[i,j]);
                }
                mainPanel.Children.Add(buttonPanel);
            }

            popupBorder.Child = mainPanel;
            popup.Child = popupBorder;

            return popup;
        }

        private Button[,] CreateButtons(string[,] contents)
        {
            Button[,] result = new Button[contents.GetUpperBound(0) + 1, contents.GetLength(1)];

            for (int i = 0; i < contents.GetUpperBound(0) + 1; i++)
            {
                for (int j = 0; j < contents.GetLength(1); j++)
                {
                    Button button = new Button
                    {
                        Content = contents[i, j],
                        Width = 50,
                        Height = 50,
                        Margin = new Thickness(1),
                    };
                    button.SetResourceReference(Button.StyleProperty, "buttonStyleLighter");
                    button.Template = (ControlTemplate)Application.Current.FindResource("btnTemplate");
                    result[i, j] = button;
                }
            }

            return result;
        }
    }
}
