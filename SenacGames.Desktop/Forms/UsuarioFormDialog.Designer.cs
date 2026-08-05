namespace SenacGames.Desktop.Forms
{
    partial class UsuarioFormDialog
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            btnCancelar = new Guna.UI2.WinForms.Guna2Button();
            btnSalvar = new Guna.UI2.WinForms.Guna2Button();
            txtSenha = new Guna.UI2.WinForms.Guna2TextBox();
            txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            lblPerfil = new Label();
            lblSenha = new Label();
            lblEmail = new Label();
            lblTituloForm = new Label();
            cmbPerfil = new ComboBox();
            lblconf = new Label();
            txtConfirmar = new Guna.UI2.WinForms.Guna2TextBox();
            lbltitulo = new Label();
            SuspendLayout();
            // 
            // btnCancelar
            // 
            btnCancelar.BorderRadius = 5;
            btnCancelar.CustomizableEdges = customizableEdges1;
            btnCancelar.DisabledState.BorderColor = Color.DarkGray;
            btnCancelar.DisabledState.CustomBorderColor = Color.DarkGray;
            btnCancelar.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnCancelar.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnCancelar.FillColor = Color.LightGray;
            btnCancelar.Font = new Font("Segoe UI", 9F);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(188, 391);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnCancelar.Size = new Size(91, 39);
            btnCancelar.TabIndex = 18;
            btnCancelar.Text = " Cancelar";
            btnCancelar.Click += btnCancelar_Click_1;
            // 
            // btnSalvar
            // 
            btnSalvar.BorderRadius = 5;
            btnSalvar.CustomizableEdges = customizableEdges3;
            btnSalvar.DisabledState.BorderColor = Color.DarkGray;
            btnSalvar.DisabledState.CustomBorderColor = Color.DarkGray;
            btnSalvar.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnSalvar.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnSalvar.FillColor = Color.Green;
            btnSalvar.Font = new Font("Segoe UI", 9F);
            btnSalvar.ForeColor = Color.White;
            btnSalvar.Location = new Point(36, 391);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnSalvar.Size = new Size(135, 39);
            btnSalvar.TabIndex = 17;
            btnSalvar.Text = "💾 Criar Usuário";
            btnSalvar.Click += btnSalvar_Click_1;
            // 
            // txtSenha
            // 
            txtSenha.BorderRadius = 7;
            txtSenha.CustomizableEdges = customizableEdges5;
            txtSenha.DefaultText = "";
            txtSenha.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtSenha.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtSenha.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtSenha.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtSenha.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSenha.Font = new Font("Segoe UI", 9F);
            txtSenha.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSenha.Location = new Point(36, 185);
            txtSenha.Name = "txtSenha";
            txtSenha.PlaceholderText = "........";
            txtSenha.SelectedText = "";
            txtSenha.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtSenha.Size = new Size(438, 36);
            txtSenha.TabIndex = 13;
            // 
            // txtEmail
            // 
            txtEmail.BorderRadius = 7;
            txtEmail.CustomizableEdges = customizableEdges7;
            txtEmail.DefaultText = "";
            txtEmail.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtEmail.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtEmail.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtEmail.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtEmail.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtEmail.Font = new Font("Segoe UI", 9F);
            txtEmail.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtEmail.Location = new Point(37, 107);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "usuario@email.com";
            txtEmail.SelectedText = "";
            txtEmail.ShadowDecoration.CustomizableEdges = customizableEdges8;
            txtEmail.Size = new Size(442, 36);
            txtEmail.TabIndex = 15;
            // 
            // lblPerfil
            // 
            lblPerfil.AutoSize = true;
            lblPerfil.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPerfil.Location = new Point(36, 312);
            lblPerfil.Name = "lblPerfil";
            lblPerfil.Size = new Size(101, 16);
            lblPerfil.TabIndex = 6;
            lblPerfil.Text = "PERFIL (ROLE)*";
            // 
            // lblSenha
            // 
            lblSenha.AutoSize = true;
            lblSenha.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSenha.Location = new Point(36, 166);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(58, 16);
            lblSenha.TabIndex = 8;
            lblSenha.Text = "SENHA *";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(40, 88);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(59, 16);
            lblEmail.TabIndex = 10;
            lblEmail.Text = "E-MAIL *\r\n";
            // 
            // lblTituloForm
            // 
            lblTituloForm.AutoSize = true;
            lblTituloForm.Font = new Font("Yu Gothic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloForm.ForeColor = Color.FromArgb(0, 77, 147);
            lblTituloForm.Location = new Point(40, -24);
            lblTituloForm.Name = "lblTituloForm";
            lblTituloForm.Size = new Size(46, 17);
            lblTituloForm.TabIndex = 11;
            lblTituloForm.Text = "Game";
            // 
            // cmbPerfil
            // 
            cmbPerfil.FormattingEnabled = true;
            cmbPerfil.Items.AddRange(new object[] { "User", "Admin" });
            cmbPerfil.Location = new Point(37, 331);
            cmbPerfil.Name = "cmbPerfil";
            cmbPerfil.Size = new Size(438, 23);
            cmbPerfil.TabIndex = 19;
            // 
            // lblconf
            // 
            lblconf.AutoSize = true;
            lblconf.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblconf.Location = new Point(37, 239);
            lblconf.Name = "lblconf";
            lblconf.Size = new Size(135, 16);
            lblconf.TabIndex = 7;
            lblconf.Text = "CONFIRMAR SENHA *";
            // 
            // txtConfirmar
            // 
            txtConfirmar.BorderRadius = 7;
            txtConfirmar.CustomizableEdges = customizableEdges9;
            txtConfirmar.DefaultText = "";
            txtConfirmar.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtConfirmar.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtConfirmar.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtConfirmar.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtConfirmar.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtConfirmar.Font = new Font("Segoe UI", 9F);
            txtConfirmar.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtConfirmar.Location = new Point(36, 258);
            txtConfirmar.Name = "txtConfirmar";
            txtConfirmar.PlaceholderText = ".........";
            txtConfirmar.SelectedText = "";
            txtConfirmar.ShadowDecoration.CustomizableEdges = customizableEdges10;
            txtConfirmar.Size = new Size(442, 36);
            txtConfirmar.TabIndex = 12;
            // 
            // lbltitulo
            // 
            lbltitulo.AutoSize = true;
            lbltitulo.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbltitulo.ForeColor = Color.FromArgb(0, 77, 147);
            lbltitulo.Location = new Point(40, 36);
            lbltitulo.Name = "lbltitulo";
            lbltitulo.Size = new Size(143, 21);
            lbltitulo.TabIndex = 20;
            lbltitulo.Text = "\U0001f9d1‍💼 Novo Usuário";
            // 
            // UsuarioFormDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(514, 461);
            Controls.Add(lbltitulo);
            Controls.Add(cmbPerfil);
            Controls.Add(btnCancelar);
            Controls.Add(btnSalvar);
            Controls.Add(txtConfirmar);
            Controls.Add(txtSenha);
            Controls.Add(txtEmail);
            Controls.Add(lblPerfil);
            Controls.Add(lblconf);
            Controls.Add(lblSenha);
            Controls.Add(lblEmail);
            Controls.Add(lblTituloForm);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "UsuarioFormDialog";
            Text = "Novo Usuário";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Button btnCancelar;
        private Guna.UI2.WinForms.Guna2Button btnSalvar;
        private Guna.UI2.WinForms.Guna2TextBox txtSenha;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
        private Label lblPerfil;
        private Label lblSenha;
        private Label lblEmail;
        private Label lblTituloForm;
        private ComboBox cmbPerfil;
        private Label lblconf;
        private Guna.UI2.WinForms.Guna2TextBox txtConfirmar;
        private Label lbltitulo;
    }
}