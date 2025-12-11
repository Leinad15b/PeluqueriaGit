namespace peluqueria
{
    // CORREGIDO: Ahora se llama EditarUsuarios (igual que tu Form)
    partial class EditarUsuarios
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
            // CORREGIDO: typeof(EditarUsuarios)
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditarUsuarios));
            panelMenu = new Panel();
            panel2 = new Panel();
            btnClientes = new Button();
            panel1 = new Panel();
            logOutButton = new Button();
            btnEmpleados = new Button();
            btnServicios = new Button();
            pictureBox1 = new PictureBox();
            btnInicio = new Button();
            panelArribaAnyadirGrupos = new Panel();
            pictureBox2 = new PictureBox();
            label1 = new Label();
            label3 = new Label();
            label2 = new Label();
            label7 = new Label();
            txtBoxUsernameEdicionUsuario = new TextBox();
            btnGuardarEdicionUsuario = new Button();
            label6 = new Label();
            txtBoxContraseñaContrasenyaEdicionUsuario = new TextBox();
            label5 = new Label();
            txtBoxEmailEdicionUsuario = new TextBox();
            label4 = new Label();
            txtBoxNombreEdicionUsuario = new TextBox();
            panelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelArribaAnyadirGrupos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.DarkGray;
            panelMenu.Controls.Add(panel2);
            panelMenu.Controls.Add(btnClientes);
            panelMenu.Controls.Add(panel1);
            panelMenu.Controls.Add(logOutButton);
            panelMenu.Controls.Add(btnEmpleados);
            panelMenu.Controls.Add(btnServicios);
            panelMenu.Controls.Add(pictureBox1);
            panelMenu.Controls.Add(btnInicio);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(181, 691);
            panelMenu.TabIndex = 8;
            // 
            // panel2
            // 
            panel2.Location = new Point(181, 77);
            panel2.Name = "panel2";
            panel2.Size = new Size(875, 105);
            panel2.TabIndex = 12;
            // 
            // btnClientes
            // 
            btnClientes.FlatStyle = FlatStyle.Flat;
            btnClientes.Location = new Point(45, 370);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(75, 27);
            btnClientes.TabIndex = 8;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Location = new Point(181, 352);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 100);
            panel1.TabIndex = 7;
            // 
            // logOutButton
            // 
            logOutButton.FlatStyle = FlatStyle.Flat;
            logOutButton.Location = new Point(26, 627);
            logOutButton.Name = "logOutButton";
            logOutButton.Size = new Size(123, 27);
            logOutButton.TabIndex = 5;
            logOutButton.Text = "Cerrar sesión";
            logOutButton.UseVisualStyleBackColor = true;
            // 
            // btnEmpleados
            // 
            btnEmpleados.FlatStyle = FlatStyle.Flat;
            btnEmpleados.Location = new Point(45, 285);
            btnEmpleados.Name = "btnEmpleados";
            btnEmpleados.Size = new Size(75, 27);
            btnEmpleados.TabIndex = 3;
            btnEmpleados.Text = "Empleados";
            btnEmpleados.UseVisualStyleBackColor = true;
            // 
            // btnServicios
            // 
            btnServicios.FlatStyle = FlatStyle.Flat;
            btnServicios.Location = new Point(45, 204);
            btnServicios.Name = "btnServicios";
            btnServicios.Size = new Size(75, 23);
            btnServicios.TabIndex = 2;
            btnServicios.Text = "Servicios";
            btnServicios.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(181, 77);
            pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // btnInicio
            // 
            btnInicio.FlatStyle = FlatStyle.Flat;
            btnInicio.Location = new Point(45, 118);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(75, 23);
            btnInicio.TabIndex = 0;
            btnInicio.Text = "Inicio";
            btnInicio.UseVisualStyleBackColor = true;
            // 
            // panelArribaAnyadirGrupos
            // 
            panelArribaAnyadirGrupos.Controls.Add(pictureBox2);
            panelArribaAnyadirGrupos.Controls.Add(label1);
            panelArribaAnyadirGrupos.Dock = DockStyle.Top;
            panelArribaAnyadirGrupos.Location = new Point(181, 0);
            panelArribaAnyadirGrupos.Name = "panelArribaAnyadirGrupos";
            panelArribaAnyadirGrupos.Size = new Size(875, 77);
            panelArribaAnyadirGrupos.TabIndex = 10;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(224, 9);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(100, 50);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(330, 9);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.Yes;
            label1.Size = new Size(328, 47);
            label1.TabIndex = 0;
            label1.Text = "EDITAR USUARIOS";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.Control;
            label3.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(255, 128, 128);
            label3.Location = new Point(448, 169);
            label3.Name = "label3";
            label3.Size = new Size(329, 40);
            label3.TabIndex = 12;
            label3.Text = "EDICIÓN DE USUARIOS";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(255, 128, 128);
            label2.Location = new Point(448, 114);
            label2.Name = "label2";
            label2.Size = new Size(177, 25);
            label2.TabIndex = 11;
            label2.Text = "EDITAR USUARIOS";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(444, 320);
            label7.Name = "label7";
            label7.Size = new Size(109, 15);
            label7.TabIndex = 57;
            label7.Text = "Nombre de usuario";
            // 
            // txtBoxUsernameEdicionUsuario
            // 
            txtBoxUsernameEdicionUsuario.Location = new Point(427, 352);
            txtBoxUsernameEdicionUsuario.Name = "txtBoxUsernameEdicionUsuario";
            txtBoxUsernameEdicionUsuario.Size = new Size(359, 23);
            txtBoxUsernameEdicionUsuario.TabIndex = 56;
            // 
            // btnGuardarEdicionUsuario
            // 
            btnGuardarEdicionUsuario.BackColor = Color.IndianRed;
            btnGuardarEdicionUsuario.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardarEdicionUsuario.Location = new Point(444, 615);
            btnGuardarEdicionUsuario.Name = "btnGuardarEdicionUsuario";
            btnGuardarEdicionUsuario.Size = new Size(321, 36);
            btnGuardarEdicionUsuario.TabIndex = 55;
            btnGuardarEdicionUsuario.Text = "GUARDAR";
            btnGuardarEdicionUsuario.UseVisualStyleBackColor = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(444, 509);
            label6.Name = "label6";
            label6.Size = new Size(67, 15);
            label6.TabIndex = 54;
            label6.Text = "Contraseña";
            // 
            // txtBoxContraseñaContrasenyaEdicionUsuario
            // 
            txtBoxContraseñaContrasenyaEdicionUsuario.Location = new Point(427, 541);
            txtBoxContraseñaContrasenyaEdicionUsuario.Name = "txtBoxContraseñaContrasenyaEdicionUsuario";
            txtBoxContraseñaContrasenyaEdicionUsuario.PasswordChar = '*';
            txtBoxContraseñaContrasenyaEdicionUsuario.Size = new Size(359, 23);
            txtBoxContraseñaContrasenyaEdicionUsuario.TabIndex = 53;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(444, 415);
            label5.Name = "label5";
            label5.Size = new Size(105, 15);
            label5.TabIndex = 52;
            label5.Text = "Correo electrónico";
            // 
            // txtBoxEmailEdicionUsuario
            // 
            txtBoxEmailEdicionUsuario.Location = new Point(427, 452);
            txtBoxEmailEdicionUsuario.Name = "txtBoxEmailEdicionUsuario";
            txtBoxEmailEdicionUsuario.Size = new Size(359, 23);
            txtBoxEmailEdicionUsuario.TabIndex = 51;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(444, 235);
            label4.Name = "label4";
            label4.Size = new Size(51, 15);
            label4.TabIndex = 50;
            label4.Text = "Nombre";
            // 
            // txtBoxNombreEdicionUsuario
            // 
            txtBoxNombreEdicionUsuario.Location = new Point(427, 267);
            txtBoxNombreEdicionUsuario.Name = "txtBoxNombreEdicionUsuario";
            txtBoxNombreEdicionUsuario.Size = new Size(359, 23);
            txtBoxNombreEdicionUsuario.TabIndex = 49;
            // 
            // EditarUsuarios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1056, 691);
            Controls.Add(label7);
            Controls.Add(txtBoxUsernameEdicionUsuario);
            Controls.Add(btnGuardarEdicionUsuario);
            Controls.Add(label6);
            Controls.Add(txtBoxContraseñaContrasenyaEdicionUsuario);
            Controls.Add(label5);
            Controls.Add(txtBoxEmailEdicionUsuario);
            Controls.Add(label4);
            Controls.Add(txtBoxNombreEdicionUsuario);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(panelArribaAnyadirGrupos);
            Controls.Add(panelMenu);
            // CORREGIDO: Name = "EditarUsuarios"
            Name = "EditarUsuarios";
            Text = "EditarUsuarios";
            panelMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelArribaAnyadirGrupos.ResumeLayout(false);
            panelArribaAnyadirGrupos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelMenu;
        private Panel panel2;
        private Button btnClientes;
        private Panel panel1;
        private Button logOutButton;
        private Button btnEmpleados;
        private Button btnServicios;
        private PictureBox pictureBox1;
        private Button btnInicio;
        private Panel panelArribaAnyadirGrupos;
        private PictureBox pictureBox2;
        private Label label1;
        private Label label3;
        private Label label2;
        private Label label7;
        private TextBox txtBoxUsernameEdicionUsuario;
        private Button btnGuardarEdicionUsuario;
        private Label label6;
        private TextBox txtBoxContraseñaContrasenyaEdicionUsuario;
        private Label label5;
        private TextBox txtBoxEmailEdicionUsuario;
        private Label label4;
        private TextBox txtBoxNombreEdicionUsuario;
    }
}