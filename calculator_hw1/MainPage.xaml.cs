using Microsoft.Maui.Controls;
using System;

namespace calculator_hw1 
{
    public partial class MainPage : ContentPage
    {
        private double firstNumber = 0; 
        private string currentOperator = null; 
        private bool isOperatorSelected = false; 

        public MainPage()
        {
            InitializeComponent();
        }
        
        private void OnOperatorClicked(object sender, EventArgs e)
        {
            if (double.TryParse(NumberEntry.Text, out double number))
            {
                firstNumber = number;
                
                Button button = sender as Button;
                currentOperator = button.Text;
                NumberEntry.Text = string.Empty;
                isOperatorSelected = true;
                ResultLabel.Text = $"{firstNumber} {currentOperator}";
            }
            else
            {
                ResultLabel.Text = "Geçersiz Sayı!";
                NumberEntry.Text = string.Empty;
                currentOperator = null;
                isOperatorSelected = false;
            }
        }
        
        private void OnEqualsClicked(object sender, EventArgs e)
        {
            if (currentOperator == null || !double.TryParse(NumberEntry.Text, out double secondNumber))
            {
                return;
            }

            double result = 0;
            
            switch (currentOperator)
            {
                case "+":
                    result = firstNumber + secondNumber;
                    break;
                case "-":
                    result = firstNumber - secondNumber;
                    break;
                case "×": 
                    result = firstNumber * secondNumber;
                    break;
                case "÷": 
                    if (secondNumber != 0)
                    {
                        result = firstNumber / secondNumber;
                    }
                    else
                    {
                        ResultLabel.Text = "Sıfıra Bölünemez!";
                        ResetCalculatorState();
                        return;
                    }
                    break;
            }
            
            ResultLabel.Text = result.ToString();
            
            firstNumber = result;
            currentOperator = null;
            isOperatorSelected = false;
            NumberEntry.Text = result.ToString(); 
        }
        
        private void ResetCalculatorState()
        {
            firstNumber = 0;
            currentOperator = null;
            isOperatorSelected = false;
            NumberEntry.Text = string.Empty;
        }
    }
}
