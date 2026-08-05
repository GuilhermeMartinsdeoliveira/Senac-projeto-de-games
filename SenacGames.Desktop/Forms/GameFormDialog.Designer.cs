namespace SenacGames.Desktop.Forms
{
    partial class GameFormDialog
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            lblTituloForm = new Label();
            lblCampTitulo = new Label();
            lblCampDesc = new Label();
            lblCampAno = new Label();
            lblCampCover = new Label();
            lblCampCategoria = new Label();
            txtTitulo = new Guna.UI2.WinForms.Guna2TextBox();
            txtdescricao = new Guna.UI2.WinForms.Guna2TextBox();
            txtAno = new Guna.UI2.WinForms.Guna2TextBox();
            txtCoverUrl = new Guna.UI2.WinForms.Guna2TextBox();
            chkDestaque = new CheckBox();
            btnSalvar = new Guna.UI2.WinForms.Guna2Button();
            btnCancelar = new Guna.UI2.WinForms.Guna2Button();
            cmbCategoria = new ComboBox();
            SuspendLayout();
            // 
            // lblTituloForm
            // 
            lblTituloForm.AutoSize = true;
            lblTituloForm.Font = new Font("Yu Gothic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloForm.ForeColor = Color.FromArgb(0, 77, 147);
            lblTituloForm.Location = new Point(39, 48);
            lblTituloForm.Name = "lblTituloForm";
            lblTituloForm.Size = new Size(46, 17);
            lblTituloForm.TabIndex = 0;
            lblTituloForm.Text = "Game";
            // 
            // lblCampTitulo
            // 
            lblCampTitulo.AutoSize = true;
            lblCampTitulo.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCampTitulo.Location = new Point(35, 83);
            lblCampTitulo.Name = "lblCampTitulo";
            lblCampTitulo.Size = new Size(118, 16);
            lblCampTitulo.TabIndex = 0;
            lblCampTitulo.Text = "TÍTULO DO GAME*";
            // 
            // lblCampDesc
            // 
            lblCampDesc.AutoSize = true;
            lblCampDesc.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCampDesc.Location = new Point(39, 158);
            lblCampDesc.Name = "lblCampDesc";
            lblCampDesc.Size = new Size(79, 16);
            lblCampDesc.TabIndex = 0;
            lblCampDesc.Text = "DESCRIÇÃO";
            // 
            // lblCampAno
            // 
            lblCampAno.AutoSize = true;
            lblCampAno.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCampAno.Location = new Point(39, 291);
            lblCampAno.Name = "lblCampAno";
            lblCampAno.Size = new Size(148, 16);
            lblCampAno.TabIndex = 0;
            lblCampAno.Text = "ANO DE LANÇAMENTO*";
            // 
            // lblCampCover
            // 
            lblCampCover.AutoSize = true;
            lblCampCover.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCampCover.Location = new Point(39, 360);
            lblCampCover.Name = "lblCampCover";
            lblCampCover.Size = new Size(87, 16);
            lblCampCover.TabIndex = 0;
            lblCampCover.Text = "URL DA CAPA";
            // 
            // lblCampCategoria
            // 
            lblCampCategoria.AutoSize = true;
            lblCampCategoria.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCampCategoria.Location = new Point(39, 428);
            lblCampCategoria.Name = "lblCampCategoria";
            lblCampCategoria.Size = new Size(84, 16);
            lblCampCategoria.TabIndex = 0;
            lblCampCategoria.Text = "CATEGORIA*";
            // 
            // txtTitulo
            // 
            txtTitulo.BorderRadius = 7;
            txtTitulo.CustomizableEdges = customizableEdges1;
            txtTitulo.DefaultText = "";
            txtTitulo.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtTitulo.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtTitulo.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtTitulo.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtTitulo.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtTitulo.Font = new Font("Segoe UI", 9F);
            txtTitulo.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtTitulo.Location = new Point(35, 101);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.PlaceholderText = "Ex: Hogwarts Legacy";
            txtTitulo.SelectedText = "";
            txtTitulo.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtTitulo.Size = new Size(442, 36);
            txtTitulo.TabIndex = 1;
            // 
            // txtdescricao
            // 
            txtdescricao.BorderRadius = 7;
            txtdescricao.CustomizableEdges = customizableEdges3;
            txtdescricao.DefaultText = "";
            txtdescricao.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtdescricao.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtdescricao.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtdescricao.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtdescricao.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtdescricao.Font = new Font("Segoe UI", 9F);
            txtdescricao.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtdescricao.Location = new Point(35, 177);
            txtdescricao.Name = "txtdescricao";
            txtdescricao.PlaceholderText = "Descrição do game";
            txtdescricao.SelectedText = "";
            txtdescricao.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtdescricao.Size = new Size(442, 91);
            txtdescricao.TabIndex = 1;
            // 
            // txtAno
            // 
            txtAno.BorderRadius = 7;
            txtAno.CustomizableEdges = customizableEdges5;
            txtAno.DefaultText = "";
            txtAno.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtAno.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtAno.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtAno.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtAno.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtAno.Font = new Font("Segoe UI", 9F);
            txtAno.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtAno.Location = new Point(39, 310);
            txtAno.Name = "txtAno";
            txtAno.PlaceholderText = "Ex: 2024";
            txtAno.SelectedText = "";
            txtAno.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtAno.Size = new Size(438, 36);
            txtAno.TabIndex = 1;
            // 
            // txtCoverUrl
            // 
            txtCoverUrl.BorderRadius = 7;
            txtCoverUrl.CustomizableEdges = customizableEdges7;
            txtCoverUrl.DefaultText = "";
            txtCoverUrl.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtCoverUrl.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtCoverUrl.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtCoverUrl.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtCoverUrl.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtCoverUrl.Font = new Font("Segoe UI", 9F);
            txtCoverUrl.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtCoverUrl.Location = new Point(35, 379);
            txtCoverUrl.Name = "txtCoverUrl";
            txtCoverUrl.PlaceholderText = "https://...";
            txtCoverUrl.SelectedText = "";
            txtCoverUrl.ShadowDecoration.CustomizableEdges = customizableEdges8;
            txtCoverUrl.Size = new Size(442, 36);
            txtCoverUrl.TabIndex = 1;
            // 
            // chkDestaque
            // 
            chkDestaque.AutoSize = true;
            chkDestaque.Location = new Point(39, 486);
            chkDestaque.Name = "chkDestaque";
            chkDestaque.Size = new Size(159, 19);
            chkDestaque.TabIndex = 2;
            chkDestaque.Text = "⁕ Marcar como destaque";
            chkDestaque.UseVisualStyleBackColor = true;
            // 
            // btnSalvar
            // 
            btnSalvar.BorderRadius = 5;
            btnSalvar.CustomizableEdges = customizableEdges9;
            btnSalvar.DisabledState.BorderColor = Color.DarkGray;
            btnSalvar.DisabledState.CustomBorderColor = Color.DarkGray;
            btnSalvar.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnSalvar.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnSalvar.FillColor = Color.Green;
            btnSalvar.Font = new Font("Segoe UI", 9F);
            btnSalvar.ForeColor = Color.White;
            btnSalvar.Location = new Point(36, 525);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.ShadowDecoration.CustomizableEdges = customizableEdges10;
            btnSalvar.Size = new Size(135, 31);
            btnSalvar.TabIndex = 3;
            btnSalvar.Text = "💾 Salvar";
            btnSalvar.Click += btnSalvar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BorderRadius = 5;
            btnCancelar.CustomizableEdges = customizableEdges11;
            btnCancelar.DisabledState.BorderColor = Color.DarkGray;
            btnCancelar.DisabledState.CustomBorderColor = Color.DarkGray;
            btnCancelar.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnCancelar.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnCancelar.FillColor = Color.LightGray;
            btnCancelar.Font = new Font("Segoe UI", 9F);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(193, 525);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.ShadowDecoration.CustomizableEdges = customizableEdges12;
            btnCancelar.Size = new Size(91, 31);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = " Cancelar";
            btnCancelar.Click += btnCancelar_Click;
            // 
            // cmbCategoria
            // 
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(39, 447);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(438, 23);
            cmbCategoria.TabIndex = 5;
            // 
            // GameFormDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(514, 581);
            Controls.Add(cmbCategoria);
            Controls.Add(btnCancelar);
            Controls.Add(btnSalvar);
            Controls.Add(chkDestaque);
            Controls.Add(txtCoverUrl);
            Controls.Add(txtAno);
            Controls.Add(txtdescricao);
            Controls.Add(txtTitulo);
            Controls.Add(lblCampCategoria);
            Controls.Add(lblCampCover);
            Controls.Add(lblCampAno);
            Controls.Add(lblCampDesc);
            Controls.Add(lblCampTitulo);
            Controls.Add(lblTituloForm);
            Name = "GameFormDialog";
            Text = "GameFormDialog";
            Load += GameFormDialog_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTituloForm;
        private Label lblCampTitulo;
        private Label lblCampDesc;
        private Label lblCampAno;
        private Label lblCampCover;
        private Label lblCampCategoria;
        private Guna.UI2.WinForms.Guna2TextBox txtTitulo;
        private Guna.UI2.WinForms.Guna2TextBox txtdescricao;
        private Guna.UI2.WinForms.Guna2TextBox txtAno;
        private Guna.UI2.WinForms.Guna2TextBox txtCoverUrl;
        private CheckBox chkDestaque;
        private Guna.UI2.WinForms.Guna2Button btnSalvar;
        private Guna.UI2.WinForms.Guna2Button btnCancelar;
        private ComboBox cmbCategoria;
    }
}