// AUthor: Claude Joeffrey Aldenson R. De Guzman
// Created: September 17, 2025
// Description: A window form that takes the user's height and weight and calculate their BMI with comments depending on what they get.

using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BmiCalculator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        // Event Handler for clicking Calculate, that calculates your weight in lbs and height in inches with numeric validation
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            double weight;
            double height;
            if (double.TryParse(textWeight.Text, out weight))
            {
                // Processing/Computing
                double bmiResultWeight = weight * 703;
                if (double.TryParse(textHeight.Text, out height))
                {
                    double bmiResultHeight = height * height;
                    double bmi = bmiResultWeight / bmiResultHeight;

                    // If statement Output that canges depending on BMI.
                    textBmiOutput.Text = "Your BMI is " + Math.Round(bmi, 1);
                    if (bmi <= 18.5)
                    {
                        textCommentOutput.Text = "Meaning you are Underweight, Go eat some more!";
                    }
                    else if (18.5 <= bmi && bmi <= 24.9)
                    {
                        textCommentOutput.Text = "Meaning you are Normal Weight, Keep it up and stay healthy!";
                    }
                    else if (25 <= bmi && bmi <= 29.9)
                    {
                        textCommentOutput.Text = "Meaning you are Over Weight, cut down a little and do some exercise.";
                    }
                    else if (30 <= bmi && bmi <= 34.9)
                    {
                        textCommentOutput.Text = "Meaning you are Obese, It's time to hit the gym and eat healthy foods with low calories!";
                    }
                    else if (35 <= bmi)
                    {
                        textCommentOutput.Text = "Meaning you have Extreme Obesity, We suggest you do something about it, like hitting the gym and eating healthy foods with low calories";
                    }
                }
                else
                {
                    MessageBox.Show("Your entry of \"" + textWeight.Text + " or " + textHeight.Text + "\" is not a valid number.");
                }
            }
            else
            {
                MessageBox.Show("Your entry of \"" + textWeight.Text + " or " + textHeight.Text + "\" is not a valid number.");
            }
        }

        // Resets the form
        private void buttonClear_Click(object sender, RoutedEventArgs e)
        {
            x`textHeight.Clear();
            textWeight.Clear();
            textBmiOutput.Text = "";
            textCommentOutput.Text = "";
            textWeight.Focus();
        }
    }
}