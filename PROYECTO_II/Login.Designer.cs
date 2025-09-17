namespace PROYECTO_II
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            UserBox = new TextBox();
            UsuarioLabel = new Label();
            PassLabel = new Label();
            PassBox = new TextBox();
            RegisText = new LinkLabel();
            LoginBtn = new Button();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // UserBox
            // 
            UserBox.Location = new Point(26, 54);
            UserBox.Name = "UserBox";
            UserBox.Size = new Size(84, 23);
            UserBox.TabIndex = 0;
            // 
            // UsuarioLabel
            // 
            UsuarioLabel.AutoSize = true;
            UsuarioLabel.Location = new Point(45, 36);
            UsuarioLabel.Name = "UsuarioLabel";
            UsuarioLabel.Size = new Size(47, 15);
            UsuarioLabel.TabIndex = 1;
            UsuarioLabel.Text = "Usuario";
            // 
            // PassLabel
            // 
            PassLabel.AutoSize = true;
            PassLabel.Location = new Point(35, 96);
            PassLabel.Name = "PassLabel";
            PassLabel.Size = new Size(67, 15);
            PassLabel.TabIndex = 3;
            PassLabel.Text = "Contraseña";
            // 
            // PassBox
            // 
            PassBox.Location = new Point(26, 114);
            PassBox.Name = "PassBox";
            PassBox.Size = new Size(84, 23);
            PassBox.TabIndex = 2;
            // 
            // RegisText
            // 
            RegisText.AutoSize = true;
            RegisText.Location = new Point(173, 194);
            RegisText.Name = "RegisText";
            RegisText.Size = new Size(64, 15);
            RegisText.TabIndex = 7;
            RegisText.TabStop = true;
            RegisText.Text = "Registrarse";
            RegisText.LinkClicked += RegisText_LinkClicked;
            // 
            // LoginBtn
            // 
            LoginBtn.Location = new Point(26, 159);
            LoginBtn.Name = "LoginBtn";
            LoginBtn.Size = new Size(84, 23);
            LoginBtn.TabIndex = 12;
            LoginBtn.Text = "Login";
            LoginBtn.UseVisualStyleBackColor = true;
            LoginBtn.Click += LoginBtn_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(141, 46);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(129, 148);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 15;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Bahnschrift SemiCondensed", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(163, 22);
            label1.Name = "label1";
            label1.Size = new Size(84, 23);
            label1.TabIndex = 14;
            label1.Text = "INGRESAR";
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(288, 222);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(LoginBtn);
            Controls.Add(PassLabel);
            Controls.Add(PassBox);
            Controls.Add(UsuarioLabel);
            Controls.Add(UserBox);
            Controls.Add(RegisText);
            Name = "Login";
            Text = "Ingreso";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox UserBox;
        private Label UsuarioLabel;
        private Label PassLabel;
        private TextBox PassBox;
        private Button LogIn;
        private LinkLabel RegisText;
        private Button LoginBtn;
        private PictureBox pictureBox1;
        private Label label1;
    }
}
