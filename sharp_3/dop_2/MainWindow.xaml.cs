using OxyPlot;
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

namespace dop_2
{
    public partial class MainWindow : Window
    {
        TestData mainTestData = new TestData();
        public MainWindow()
        {
            InitializeComponent();
            BindConnections(mainTestData);
        }
        public void BindConnections(TestData TD)
        {
            // Ввод границ сетки
            Binding a_bind = new Binding();
            a_bind.Source = TD;
            a_bind.Path = new PropertyPath("a");
            a.SetBinding(TextBox.TextProperty, a_bind);
            Binding b_bind = new Binding();
            b_bind.Source = TD;
            b_bind.Path = new PropertyPath("b");
            b.SetBinding(TextBox.TextProperty, b_bind);
        }
        private void ButtonClickDraw(object sender, RoutedEventArgs e)
        {
            try
            {
                mainTestData.InitializeThroughControl();
                Plot.Model = mainTestData.plotModel.plotModel;
                //mainTestData.plotModel = new Plotter(mainTestData.grid, mainTestData.func);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void CheckControls_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            try
            {
                string[] fields = { "a>=b" };
                bool canExecute = fields.All(field => mainTestData[field] == null);
                e.CanExecute = canExecute;
            }
            catch (Exception ex)
            {
                e.CanExecute = false;
            }
        }
    }
}