using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace PROYECTO_II
{
    public partial class Registro : Form
    {
        public Registro()
        {
            InitializeComponent();
        }

        private void LogIn_Click(object sender, EventArgs e)
        {
            var registro = new ingreso_registro();
            registro.registrar(UserBox.Text, PassBox.Text);
        }
    }
}