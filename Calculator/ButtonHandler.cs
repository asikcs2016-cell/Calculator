using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace Calculator
{
    internal class ButtonHandler
    {
        private readonly HashSet<string> _delayedOperators = new HashSet<string> { "^", "mod" }; 
        private double _firstNumber = 0;
        private double _secondNumber = 0;
        private double? _baseNumber = 0;
        private bool _resultDisplayed = false;
        private string _operator;
        private string _lastOperator;

        private readonly Dictionary<string, Action> _buttonActions;

        private Calculater _calculater;
        private TextBlock _outputText;
        private TextBlock _operatorText;
        public ButtonHandler(Calculater calculater, TextBlock outputText, TextBlock operatorText)
        {
            _calculater = calculater;
            _outputText = outputText;
            _operatorText = operatorText;

            _buttonActions = new Dictionary<string, Action>
            {
                { "+", () => OperatorButton("+") },
                { "-", () => OperatorButton("-") },
                { "×", () => OperatorButton("×") },
                { "÷", () => OperatorButton("÷") },
                { "x^y", () => OperatorButton("^") },

                { "%", OperatorPercent },
                { "¹/x", OneDivideOfNumber },
                { "x²", PowNumber },
                { "²√x", SqrtNumber },
                { "+/-", ToggleSign },
                { ",", AddDecimalPoint },
                { "C", ClearOutputText },
                { "CE", ClearOutputText },
                { "⌫", DeleteLastCharacter },
                { "=", Equals },

                { "π", OutputPi },
                { "e", OutputE },
                { "|x|", Abs },
                { "exp", Exp },
                { "mod", Mod },
                { "(", () => EnterStaples("(") },
                { ")", () => EnterStaples(")") },
                { "n!", Factorial },
                { "10^x", TenPow },
                { "log", Log },
                { "ln", Ln },
                { "sin", () => ApplyFunctionToLastOperand(_calculater.Sin, "sin({x})") },
                { "cos", () => ApplyFunctionToLastOperand(_calculater.Cos, "cos({x})") },
                { "tan", () => ApplyFunctionToLastOperand(_calculater.Tan, "tan({x})") },
                { "sec", () => ApplyFunctionToLastOperand(_calculater.Sec, "sec({x})") },
                { "csc", () => ApplyFunctionToLastOperand(_calculater.Csc, "csc({x})") },
                { "cot", () => ApplyFunctionToLastOperand(_calculater.Cot, "cot({x})") },
                { "floor", () => ApplyFunctionToLastOperand(_calculater.Floor, "floor({x})") },
                { "ceil", () => ApplyFunctionToLastOperand(_calculater.Ceil, "ceil({x})") },
                { "rand", () => Rand() },
                { "→dms", () => ApplyFunctionToLastOperand(_calculater.Dms, "dms({x})") }
            };
        }

        public void Button_Click(object sender, RoutedEventArgs e)
        {
            string content =  ((Button)sender).Content.ToString();

            if (int.TryParse(content, out _) || content == ",")
            {
                NumericButton(content);
                return;
            }

            if (_buttonActions.TryGetValue(content, out var action))
            {
                action();
            }
            else
            {
                // Обработка кнопок, которых нет в словаре (например, "2nd")
            }
        }

        private void ApplyFunctionToLastOperand(Func<double, double> func, string operatorDescription)
        {
            double res = Convert.ToDouble(_outputText.Text);
            double beforeRes = res;
            string operatorText = "";
            res = func(res);

            if (_firstNumber == 0)
            {
                _firstNumber = res;
                UpdateOutput(res.ToString());
            }


            else
            {
                operatorText = $"{_firstNumber} {_operator}";
                _secondNumber = res;
                OperatorButton(_operator, _secondNumber);
            }
            _operatorText.Text = $"{operatorText} {operatorDescription.Replace("{x}", beforeRes.ToString())}";
            _resultDisplayed = true;
        }

        private void NumericButton (string content)
        {
            if (_resultDisplayed)
            {
                UpdateOutput("0");
                UpdateOperatorText($"{_firstNumber} {_operator}");
                _resultDisplayed = false;
            }

            if (_outputText.Text == "0")
            {
                UpdateOutput(content);
            }

            else
            {
                _outputText.Text += content;
            }
        }

        private void OperatorButton (string operatorString, double secondNumber = 0)
        {
            if (_firstNumber == 0)
            {
                _firstNumber = Convert.ToDouble(_outputText.Text);
                _operator = operatorString;
                UpdateOutput("0");
                UpdateOperatorText($"{_firstNumber} {_operator}");
            }

            else
            {
                if (_resultDisplayed == false)
                {
                    _lastOperator = _operator;
                    _secondNumber = secondNumber == 0 ? Convert.ToDouble(_outputText.Text) : secondNumber;

                    if (_delayedOperators.Contains(operatorString) && _baseNumber == null)
                    {
                        _operator = operatorString;
                        _baseNumber = _secondNumber;
                        UpdateOutput("0");
                        UpdateOperatorText($"{_firstNumber} {_lastOperator} {_baseNumber} {_operator}");
                        return;
                    }

                    string operatorsText = $"{_firstNumber} {_operator} {_secondNumber} = ";

                    if (_baseNumber != null)
                    {
                        double th = Convert.ToDouble(_outputText.Text);
                        _secondNumber = _calculater.Calculate((double)_baseNumber, th, _operator);
                        operatorsText = $"{_firstNumber} {_lastOperator} {_baseNumber} {_operator} {th} =";
                        _baseNumber = null;
                    }

                    _firstNumber = _calculater.Calculate(_firstNumber, _secondNumber, _operator);
                    UpdateOutput($"{_firstNumber}");
                    _resultDisplayed = true;
                }
                _operator = operatorString;
                UpdateOperatorText($"{_firstNumber} {_operator}");
            }
        }

        private void OneDivideOfNumber() => ApplyFunctionToLastOperand(_calculater.OneDivideOfNumber, "1/{x}");

        private void PowNumber() => ApplyFunctionToLastOperand(_calculater.PowNumber, "sqr({x})");
        private void SqrtNumber() => ApplyFunctionToLastOperand(_calculater.SqrtNumber, "²√{x}");

        private void OperatorPercent ()
        {
            _outputText.Text = _calculater.CalculatePercent(_firstNumber, _secondNumber, _operator).ToString();
        }

        private void ClearOutputText ()
        {
            _outputText.Text = "0";
            _operatorText.Text = "";
            _firstNumber = 0;
            _secondNumber = 0;
            _operator = null;
        }

        private void DeleteLastCharacter ()
        {
            if (string.IsNullOrEmpty(_outputText.Text)) return;

            int length = _outputText.Text.Length;

            _outputText.Text = length == 1 ? "0" : _outputText.Text.Substring(0, length - 1);
        }

        private void Equals()
        {
            if (_operator == null)
                return;

            if (_resultDisplayed == false)
                _secondNumber = Convert.ToDouble(_outputText.Text);

            _operatorText.Text = $"{_firstNumber} {_operator} {_secondNumber} =";
            _firstNumber = _calculater.Calculate(_firstNumber, _secondNumber, _operator);
            _outputText.Text = $"{_firstNumber}";
            _resultDisplayed = true;
        }

        private void ToggleSign()
        {
            if (double.TryParse(_outputText.Text, out double value))
            {
                value = -value;
                _outputText.Text = value.ToString();
            }
        }

        private void AddDecimalPoint()
        {
            if (_resultDisplayed)
            {
                _outputText.Text = "0";
                _operatorText.Text = "";
                _resultDisplayed = false;
            }

            if (!_outputText.Text.Contains(","))
            {
                _outputText.Text += ",";
            }
        }

        private void OutputPi ()
        {
            _outputText.Text = _calculater.Pi.ToString();
            UpdateOperatorText("");
        }

        private void OutputE ()
        {
            _outputText.Text = _calculater.E.ToString();
            UpdateOperatorText("");
        }

        private void Abs() => ApplyFunctionToLastOperand(_calculater.Abs, "abs({x})");

        private void Exp ()
        {
            _firstNumber = Convert.ToDouble(_outputText.Text);
            _outputText.Text = _calculater.Exp(_firstNumber).ToString();
        }

        private void Mod ()
        {
            _outputText.Text = _calculater.Mod(_firstNumber, _secondNumber).ToString();
        }

        private void EnterStaples (string content)
        {
            _operatorText.Text += content;
        }

        private void Factorial() => ApplyFunctionToLastOperand(_calculater.Factorial, "fact({x})");

        private void Pow ()
        {
            _outputText.Text = _calculater.Pow(_firstNumber, _secondNumber).ToString();
        }

        private void TenPow() => ApplyFunctionToLastOperand(_calculater.TenPower, "10^{x}");

        private void Log() => ApplyFunctionToLastOperand(_calculater.Log, "log({x})");

        private void Ln() => ApplyFunctionToLastOperand(_calculater.Ln, "ln({x})");

        private void Rand ()
        {
            double rand = _calculater.Rand();
            ClearOutputText();
            UpdateOutput(rand.ToString());
        }

        private void UpdateOutput(string text)
        {
            _outputText.Text = text;
        }

        private void UpdateOperatorText(string text)
        {
            _operatorText.Text = text;
        }
    }
}
