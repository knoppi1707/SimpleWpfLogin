using System.Windows;


namespace WpfLoginDemo
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }


        private void Login_Click(object sender, RoutedEventArgs e)
        {
            if (txtUser.Text == "admin" && txtPass.Password == "1234")
            {
                lblMsg.Foreground = System.Windows.Media.Brushes.Green;
                lblMsg.Text = "Login erfolgreich!";
            }
            else
            {
                lblMsg.Foreground = System.Windows.Media.Brushes.Red;
                lblMsg.Text = "Falsche Login-Daten!";
            }
        }
    }
}