using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows;

namespace Calculator
{
    internal class ButtonPanelBuilder
    {
        private Calculater _calculator;
        private TextBlock _outputText;
        private TextBlock _operatorText;

        private double _widthGrid;
        private double _heightGrid;

        private ButtonHandler _buttonHandler;
        public ButtonPanelBuilder(Calculater calculator, TextBlock otputText, TextBlock operatorText,
            double widthGrid, double heightGrid) 
        {
            _calculator = calculator;
            _outputText = otputText;
            _operatorText = operatorText;
            _widthGrid = widthGrid;
            _heightGrid = heightGrid;
            _buttonHandler = new ButtonHandler(_calculator, _outputText, _operatorText);
        }

        public StackPanel Build(ModeCalulator modeCalulator)
        {
            BaseModeButtons modeButtons = ModeButtonsFactory.Create(modeCalulator, _buttonHandler);
            int marginForAdditionalButtons = 0;
            StackPanel result = new StackPanel();

            if (modeCalulator == ModeCalulator.Engineering)
            {
                marginForAdditionalButtons = 25;
                result.Margin = new Thickness(0, marginForAdditionalButtons, 0, 0);
            }

            double marginButton = 1;
            double heightButton = ((_heightGrid - (160 + marginForAdditionalButtons)) - ((marginButton * modeButtons.ButtonList.Count) + marginButton)) / modeButtons.ButtonList.Count; // 160 это высота первых 4 строк вместе взятых, ее мы и отнимем, что бы кнопки влезли

            result.Orientation = Orientation.Vertical;
            result.VerticalAlignment = VerticalAlignment.Stretch;

            for (int i = 0; i < modeButtons.ButtonList.Count; i++)
            {
                double widthButton = (_widthGrid - ((marginButton * modeButtons.ButtonList[i].Count) + marginButton)) / modeButtons.ButtonList[i].Count;
                StackPanel rowButtonPanel = new StackPanel();
                rowButtonPanel.Orientation = Orientation.Horizontal;
                rowButtonPanel.HorizontalAlignment = HorizontalAlignment.Stretch;

                for (int j = 0; j < modeButtons.ButtonList[i].Count; j++)
                {
                    Button button = modeButtons.ButtonList[i][j];
                    button.Width = widthButton;
                    button.Height = heightButton;
                    button.Margin = j + 1 == modeButtons.ColCount ? new Thickness(marginButton, 0, marginButton, marginButton) : new Thickness(marginButton, 0, 0, marginButton);
                    rowButtonPanel.Children.Add(button);
                }
                result.Children.Add(rowButtonPanel);
            }

            Grid.SetRow(result, 4);
            Grid.SetColumnSpan(result, 4);

            return result;
        }
    }
}
