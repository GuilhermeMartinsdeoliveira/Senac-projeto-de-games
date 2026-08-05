namespace SenacGames.Desktop.UserControls
{
    partial class PerfilUserControl
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            card = new Panel();
            pnlPerfil = new Panel();
            lblBadge = new Label();
            lblRolesValor = new Label();
            lblRolesLabel = new Label();
            lblApiValor = new Label();
            lblApiLabel = new Label();
            lblEmailValor = new Label();
            lblEmail = new Label();
            lblAvatar = new Guna.UI2.WinForms.Guna2CircleButton();
            lblNome = new Label();
            sep = new Panel();
            lblTitulo = new Label();
            card.SuspendLayout();
            pnlPerfil.SuspendLayout();
            SuspendLayout();
            // 
            // card
            // 
            card.BackColor = SystemColors.ControlLightLight;
            card.Controls.Add(pnlPerfil);
            card.Controls.Add(lblRolesValor);
            card.Controls.Add(lblRolesLabel);
            card.Controls.Add(lblApiValor);
            card.Controls.Add(lblApiLabel);
            card.Controls.Add(lblEmailValor);
            card.Controls.Add(lblEmail);
            card.Controls.Add(lblAvatar);
            card.Controls.Add(lblNome);
            card.Controls.Add(sep);
            card.Location = new Point(38, 52);
            card.Name = "card";
            card.Size = new Size(516, 382);
            card.TabIndex = 0;
            // 
            // pnlPerfil
            // 
            pnlPerfil.BackColor = SystemColors.MenuHighlight;
            pnlPerfil.Controls.Add(lblBadge);
            pnlPerfil.Location = new Point(172, 152);
            pnlPerfil.Name = "pnlPerfil";
            pnlPerfil.Size = new Size(188, 31);
            pnlPerfil.TabIndex = 5;
            // 
            // lblBadge
            // 
            lblBadge.AutoSize = true;
            lblBadge.BackColor = SystemColors.MenuHighlight;
            lblBadge.Font = new Font("Yu Gothic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBadge.ForeColor = SystemColors.ButtonHighlight;
            lblBadge.Location = new Point(70, 6);
            lblBadge.Name = "lblBadge";
            lblBadge.Size = new Size(43, 17);
            lblBadge.TabIndex = 1;
            lblBadge.Text = "Perfil";
            // 
            // lblRolesValor
            // 
            lblRolesValor.AutoSize = true;
            lblRolesValor.ForeColor = SystemColors.ControlDarkDark;
            lblRolesValor.Location = new Point(22, 348);
            lblRolesValor.Name = "lblRolesValor";
            lblRolesValor.Size = new Size(16, 15);
            lblRolesValor.TabIndex = 4;
            lblRolesValor.Text = "...";
            // 
            // lblRolesLabel
            // 
            lblRolesLabel.AutoSize = true;
            lblRolesLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRolesLabel.ForeColor = SystemColors.ControlDark;
            lblRolesLabel.Location = new Point(22, 322);
            lblRolesLabel.Name = "lblRolesLabel";
            lblRolesLabel.Size = new Size(79, 15);
            lblRolesLabel.TabIndex = 4;
            lblRolesLabel.Text = "PERMISSÕES";
            // 
            // lblApiValor
            // 
            lblApiValor.AutoSize = true;
            lblApiValor.ForeColor = SystemColors.ControlDarkDark;
            lblApiValor.Location = new Point(22, 291);
            lblApiValor.Name = "lblApiValor";
            lblApiValor.Size = new Size(16, 15);
            lblApiValor.TabIndex = 4;
            lblApiValor.Text = "...";
            // 
            // lblApiLabel
            // 
            lblApiLabel.AutoSize = true;
            lblApiLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblApiLabel.ForeColor = SystemColors.ControlDark;
            lblApiLabel.Location = new Point(22, 267);
            lblApiLabel.Name = "lblApiLabel";
            lblApiLabel.Size = new Size(98, 15);
            lblApiLabel.TabIndex = 4;
            lblApiLabel.Text = "API CONECTADA";
            // 
            // lblEmailValor
            // 
            lblEmailValor.AutoSize = true;
            lblEmailValor.ForeColor = SystemColors.ControlDarkDark;
            lblEmailValor.Location = new Point(22, 240);
            lblEmailValor.Name = "lblEmailValor";
            lblEmailValor.Size = new Size(16, 15);
            lblEmailValor.TabIndex = 4;
            lblEmailValor.Text = "...";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.ForeColor = SystemColors.ControlDark;
            lblEmail.Location = new Point(22, 220);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(50, 15);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "E-MAIL ";
            // 
            // lblAvatar
            // 
            lblAvatar.DisabledState.BorderColor = Color.DarkGray;
            lblAvatar.DisabledState.CustomBorderColor = Color.DarkGray;
            lblAvatar.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            lblAvatar.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            lblAvatar.FillColor = Color.FromArgb(0, 77, 147);
            lblAvatar.Font = new Font("Yu Gothic", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAvatar.ForeColor = Color.White;
            lblAvatar.Location = new Point(220, 25);
            lblAvatar.Name = "lblAvatar";
            lblAvatar.ShadowDecoration.CustomizableEdges = customizableEdges1;
            lblAvatar.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            lblAvatar.Size = new Size(88, 88);
            lblAvatar.TabIndex = 3;
            lblAvatar.Text = "U";
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNome.Location = new Point(228, 124);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(70, 21);
            lblNome.TabIndex = 2;
            lblNome.Text = "Usuário";
            // 
            // sep
            // 
            sep.ForeColor = SystemColors.ControlDark;
            sep.Location = new Point(22, 205);
            sep.Name = "sep";
            sep.Size = new Size(482, 2);
            sep.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Yu Gothic", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(38, 24);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(138, 25);
            lblTitulo.TabIndex = 6;
            lblTitulo.Text = "⚙️ Meu Perfil";
            // 
            // PerfilUserControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblTitulo);
            Controls.Add(card);
            Name = "PerfilUserControl";
            Size = new Size(593, 463);
            Load += PerfilUserControl_Load;
            card.ResumeLayout(false);
            card.PerformLayout();
            pnlPerfil.ResumeLayout(false);
            pnlPerfil.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel card;
        private Panel sep;
        private Label lblRolesValor;
        private Label lblRolesLabel;
        private Label lblApiValor;
        private Label lblApiLabel;
        private Label lblEmailValor;
        private Label lblEmail;
        private Guna.UI2.WinForms.Guna2CircleButton lblAvatar;
        private Label lblNome;
        private Label lblBadge;
        private Panel pnlPerfil;
        private Label lblTitulo;
    }
}
