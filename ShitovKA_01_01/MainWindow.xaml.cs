using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ShitovKA_01_01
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

        private void buttonBase_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(protein.Text, out int proteinValue) || !int.TryParse(carbs.Text, out int carbsValue))
            {
                MessageBox.Show("Введите целые числа в поля белков и углеводов", "Ошибка");
                return;
            }
            try
            {
                var product = new Food(name.Text, proteinValue, carbsValue);
                resultBase.Text = product.Info();
            }catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка валидации");
            }
        }

        private void button2_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(protein2.Text, out int proteinValue) || !int.TryParse(carbs2.Text, out int carbsValue) || !int.TryParse(fat2.Text, out int fatValue))
            {
                MessageBox.Show("Введите целые числа в поля белков, углеводов и жиров", "Ошибка");
                return;
            }
            try
            {
                var product = new FoodChild(name2.Text, proteinValue, carbsValue, fatValue);
                resultChild.Text = product.Info();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка валидации");
            }
        }
    }
}
