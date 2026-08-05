using SenacGames.Desktop.Helpers;
using SenacGames.Desktop.Services;
using SenacGames.Desktop.Themes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SenacGames.Desktop.UserControls
{
    public partial class PerfilUserControl : UserControl
    {
        //==============================================
        // Serviços (inicializados no load)
        //==============================================
        private Services.AuthApiService _authApiService = null!;

        /// ==============================================
        /// Construtor
        /// ==============================================
        public PerfilUserControl()
        {
            InitializeComponent();
        }

        private void PerfilUserControl_Load(object sender, EventArgs e)
        {
            //Guard
            if (DesignMode) return;

            //Inicializa os serviços de autenticação
            _authApiService = new AuthApiService();

            //Preenche os dados de seessão nas variáveis
            var displayName = SessionManager.Instance.GetDisplayName();
            var email = SessionManager.Instance.GetEmail();
            var isAdmin = SessionManager.Instance.IsAdmin;


            lblAvatar.Text = displayName.Length > 0 ? displayName.Substring(0, 1).ToUpper() : "U";

            //Preenche os campos do perfil
            lblNome.Text = displayName;
            lblEmailValor.Text = email;
            lblApiValor.Text = AppConfig.ApiBaseUrl;

            //Bagde do Perfil
            var perfil = isAdmin ? "🔑 Administrador" : "🙍 Usuário";
            var corBadge = isAdmin ? SenacTheme.LaranjaPrimario : SenacTheme.AzulPrimario;
            lblBadge.BackColor = corBadge;
            pnlPerfil.BackColor = corBadge;
            lblBadge.Text = perfil;

            // Roles - Permissões do usuário
            var roles = SessionManager.Instance.CurrentUser?.Roles ?? new List<string>();

            lblRolesValor.Text = roles.Count > 0 ? string.Join(", ", roles) : "Sem perfil atribuído";




        }
    }
}
