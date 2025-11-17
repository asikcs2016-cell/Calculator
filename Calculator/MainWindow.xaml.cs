using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace Calculator
{
    public partial class MainWindow : Window
    {
        private Calculater _calculator = new Calculater();
        private StackPanel _defaultPanel;
        private StackPanel _engineeringPanel;
        public MainWindow()
        {
            InitializeComponent();

            OutputText.Text = "0";
            OperatorsText.Text = "";
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ButtonPanelBuilder buttonPanelBuilder = new ButtonPanelBuilder(_calculator, 
                OutputText, OperatorsText, MainGrid.ActualWidth, MainGrid.ActualHeight);

            _defaultPanel = buttonPanelBuilder.Build(ModeCalulator.Default);
            _engineeringPanel = buttonPanelBuilder.Build(ModeCalulator.Engineering);

            MainGrid.Children.Add(_defaultPanel);
            MainGrid.Children.Add(_engineeringPanel);
            UpdateButtonsPanel(ModeCalulator.Default);
        }

        private void UpdateButtonsPanel(ModeCalulator modeCalulator)
        {
            switch (modeCalulator)
            {
                case ModeCalulator.Default:
                    _engineeringPanel.Visibility = Visibility.Collapsed;
                    _defaultPanel.Visibility = Visibility.Visible;
                    break;

                case ModeCalulator.Engineering:
                    _defaultPanel.Visibility = Visibility.Collapsed;
                    _engineeringPanel.Visibility = Visibility.Visible;
                    break;
            }
        }

        private void ModesCalculator_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int i = ((ComboBox)sender).SelectedIndex; 

            ModeCalulator mode = i == 0 ? ModeCalulator.Default : ModeCalulator.Engineering;
            ModeText.Text = mode == ModeCalulator.Default ? "Обычный" : "Инженерный";
            UpdateButtonsPanel(mode);
        }

        private void ToggleButton_Checked(object sender, RoutedEventArgs e)
        {
            bool? check = ((ToggleButton)sender).IsChecked;
            ResourceDictionary newTheme = null;

            newTheme = check == true ? new ResourceDictionary() { Source = new Uri("Resources\\WhiteTheme.xaml", UriKind.Relative) } :
                new ResourceDictionary() { Source = new Uri("Resources\\BlackTheme.xaml", UriKind.Relative) };

            if (newTheme != null)
            {
                Application.Current.Resources.MergedDictionaries.Clear();
                Application.Current.Resources.MergedDictionaries.Add(newTheme);
            }
        }
    }
}
