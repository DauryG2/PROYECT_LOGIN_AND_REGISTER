using Npgsql;


namespace PROYECTO_II
{
    internal class ingreso_registro
    {
        public void ingresar(string user, string pass)
        {
            var connString = "Host=localhost;Username=postgres;Password=123456;Database=Pruebas";
            var query = $"SELECT * FROM usuario WHERE usuario = '{user}' AND pass = '{pass}';";

            // Validar que los campos no estén vacíos
            if (string.IsNullOrWhiteSpace(user))
            {
                MessageBox.Show("Por favor, ingresa un usuario");
                return;
            }
            if (string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Por favor, ingresa una contraseña");
                return;
            }

            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            MessageBox.Show("¡Ingreso exitoso!");
                        }
                        else
                        {
                            MessageBox.Show("Fallo al iniciar. Por favor, revisa tu usuario y contraseña");
                        }
                    }
                }
            }
        }

        public void registrar(string user, string pass)
        {
            var connString = "Host=localhost;Username=postgres;Password=123456;Database=Pruebas";
            var query = "INSERT INTO usuario (usuario, pass) VALUES (@usuario, @pass);";

            //validar que los campos no esten vacios
            if (string.IsNullOrWhiteSpace(user))
            {
                MessageBox.Show("Por favor, ingresa un usuario");
                return;
            }
            if (string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Por favor, ingresa una contraseña");
                return;
            }

            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@usuario", user);
                    cmd.Parameters.AddWithValue("@pass", pass);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Registro exitoso!");
                }
            }
        }
    }
}
