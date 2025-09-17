using Npgsql;

namespace PROYECTO_II
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            ingreso_registro entrar = new ingreso_registro();
            entrar.ingresar(UserBox.Text, PassBox.Text);
        }

        private void RegisText_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form form = new Registro();
            form.Show();
        }
    }
}
