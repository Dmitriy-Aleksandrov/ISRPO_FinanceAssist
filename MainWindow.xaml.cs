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

namespace FinansAssist
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>   


    /// 1. Разработать приложение для финансовых пометок, траты, покупки, получения


    public class Trata
    {
        public int Id { get; set; }
        public DateTime PayDate { get; set; }
        public string Category { get; set; }
        public string Designation { get; set; }
        public double Summ { get; set; }
        public double Total { get; set; }


    }
    public partial class MainWindow : Window
    {
        private List<Trata> trates;
        private double totalscore = 10000;
        public MainWindow()
        {
            InitializeComponent();
            LoadEmployees();
            DG_Trata.ItemsSource = trates;
            ShowTotal();
        }
        private void Calculatetotal()
        {
            totalscore = trates.Sum(x => x.Summ);
        }
        private void ShowTotal()
        {
            Calculatetotal();
            Lb_Total.Content = $"Ваш счёт: {totalscore}";
            Lb_Profir.Content = $"Общая прибыль: {trates.Where(s => s.Summ > 0).Sum(x => x.Summ)}";
            Lb_Loss.Content = $"Общий убыток: {trates.Where(s => s.Summ < 0).Sum(x => x.Summ)}";
        }
        private void LoadEmployees()
        {
            trates = new List<Trata>
            {
                new Trata { Id = 0, PayDate = DateTime.Now, Category = "Пополнение счёта", Designation = "Перевод", Summ = 10000, Total = totalscore }
                
            };
        }
        private void ButtonAdd_Click(object sender, RoutedEventArgs e)
        {
            double inputSumm = double.Parse(TB_Summ.Text);
            Calculatetotal();
            var newTrata = new Trata
            {
                Id = trates.Count + 1,
                PayDate = DateTime.Now,
                Category = TB_Category.Text,
                Designation = TB_Destination.Text,
                Summ = inputSumm,
                Total = totalscore + inputSumm
            };

            trates.Add(newTrata);
            ShowTotal();
            DG_Trata.ItemsSource = null; // Обновляем источник данных
            DG_Trata.ItemsSource = trates; // Обновляем источник данных
        }
        private void DataGrid_SelectedTrata(object sender, SelectedCellsChangedEventArgs e)
        {
            if (DG_Trata.SelectedItem is Trata selectedTrata)
            {
                //Trata selected = (Trata)DG_Trata.SelectedItem;
                TB_Category.Text = selectedTrata.Category;
                TB_Destination.Text = selectedTrata.Designation;
                TB_Summ.Text = selectedTrata.Summ.ToString();
            }
            ShowTotal();

        }
        private void ButtonUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (DG_Trata.SelectedItem is Trata selectedTrata)
            {
                selectedTrata.Category = TB_Category.Text;
                selectedTrata.Designation = TB_Destination.Text;
                selectedTrata.Summ = double.Parse(TB_Summ.Text);
                Calculatetotal();
                selectedTrata.Total = totalscore;

                DG_Trata.ItemsSource = null; // Обновляем источник данных
                DG_Trata.ItemsSource = trates; // Обновляем источник данных
            }
            ShowTotal();
        }


        private void ButtonDeleteTrata_Click(object sender, RoutedEventArgs e)
        {
            Trata deleteTrata = DG_Trata.SelectedItem as Trata;
            trates.Remove(deleteTrata);
            Calculatetotal();
            DG_Trata.ItemsSource = null;
            DG_Trata.ItemsSource = trates;
            ShowTotal();
        }
    }





}
