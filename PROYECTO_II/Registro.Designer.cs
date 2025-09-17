namespace PROYECTO_II
{
    partial class Registro
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Registro));
            pictureBox1 = new PictureBox();
            label3 = new Label();
            LogIn = new Button();
            PassLabel = new Label();
            PassBox = new TextBox();
            UsuarioLabel = new Label();
            UserBox = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(141, 46);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(129, 148);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Bahnschrift SemiCondensed", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Red;
            label3.Location = new Point(150, 22);
            label3.Name = "label3";
            label3.Size = new Size(110, 23);
            label3.TabIndex = 12;
            label3.Text = "REGISTRARSE";
            // 
            // LogIn
            // 
            LogIn.Location = new Point(26, 159);
            LogIn.Name = "LogIn";
            LogIn.Size = new Size(84, 23);
            LogIn.TabIndex = 11;
            LogIn.Text = "Register";
            LogIn.UseVisualStyleBackColor = true;
            LogIn.Click += LogIn_Click;
            // 
            // PassLabel
            // 
            PassLabel.AutoSize = true;
            PassLabel.Location = new Point(35, 96);
            PassLabel.Name = "PassLabel";
            PassLabel.Size = new Size(67, 15);
            PassLabel.TabIndex = 10;
            PassLabel.Text = "Contraseña";
            // 
            // PassBox
            // 
            PassBox.Location = new Point(26, 114);
            PassBox.Name = "PassBox";
            PassBox.Size = new Size(84, 23);
            PassBox.TabIndex = 9;
            // 
            // UsuarioLabel
            // 
            UsuarioLabel.AutoSize = true;
            UsuarioLabel.Location = new Point(45, 36);
            UsuarioLabel.Name = "UsuarioLabel";
            UsuarioLabel.Size = new Size(47, 15);
            UsuarioLabel.TabIndex = 8;
            UsuarioLabel.Text = "Usuario";
            // 
            // UserBox
            // 
            UserBox.Location = new Point(26, 54);
            UserBox.Name = "UserBox";
            UserBox.Size = new Size(84, 23);
            UserBox.TabIndex = 7;
            // 
            // Registro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(288, 220);
            Controls.Add(pictureBox1);
            Controls.Add(label3);
            Controls.Add(LogIn);
            Controls.Add(PassLabel);
            Controls.Add(PassBox);
            Controls.Add(UsuarioLabel);
            Controls.Add(UserBox);
            Name = "Registro";
            Text = "Registro";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label3;
        private Button LogIn;
        private Label PassLabel;
        private TextBox PassBox;
        private Label UsuarioLabel;
        private TextBox UserBox;
    }
}