using SenacGames.Desktop.DTOs;
using SenacGames.Desktop.Themes;
using System.Configuration;



namespace SenacGames.Desktop.Forms
{
    public partial class GameFormDialog : Form
    {
        public CreateGameDto? GameDto { get; private set; }
        public UpdateGameDto? UpdateDto { get; private set; }

        private List<CategoriaResponseDto> _categorias = new();

        private GameResponseDto? _gameExistente;

        public GameFormDialog()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Construtor de produção com categorias e game opcional
        /// </summary>
        /// <param name="categorias">Lista Categorias para p combobox</param>
        /// <param name="game">null para a criação, game existente para edição</param>
        public GameFormDialog(List<CategoriaResponseDto> categorias, GameResponseDto? game)
        {
            _categorias = categorias;
            _gameExistente = game;
            InitializeComponent();
        }

        private void GameFormDialog_Load(object sender, EventArgs e)
        {
            //Guard
            if (DesignMode) return;

            //Configura título baseado no modo criação/edição
            this.Text = _gameExistente == null ? "Novo Game" : "Editar Game";
            lblTituloForm.Text = _gameExistente == null ? "➕ Novo Game" : "✏️ Editar Game";

            //Popula o combobox de categorias
            cmbCategoria.Items.Clear();
            cmbCategoria.Items.Add("Selecione uma categoria...");
            foreach (var cat in _categorias)
                cmbCategoria.Items.Add(cat.Name);
            cmbCategoria.SelectedIndex = 0;

            //Preenche campos se estiver no modo edição
            PreencherCampos();

        }

        //==========================================
        // PREENCHIMENTO (MODO EDIÇÃO)
        //==========================================
        private void PreencherCampos()
        {
            if (_gameExistente == null) return;

            txtTitulo.Text = _gameExistente.Title;
            txtdescricao.Text = _gameExistente.Description;
            txtAno.Text = _gameExistente.RealeaseYear.ToString();
            txtCoverUrl.Text = _gameExistente.CoverImageUrl;
            chkDestaque.Checked = _gameExistente.IsFeatured;

            var idx = _categorias.FindIndex(c => c.Id == _gameExistente.CategoryId);
            if (idx >= 0) cmbCategoria.SelectedIndex = idx + 1;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                MessageBox.Show("Informe o título do game", "Validação",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtAno.Text, out int ano) || ano < 1970 || ano > DateTime.Now.Year + 2)
            {
                MessageBox.Show("Informe um ano válido", "Validação",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                return;
            }

            if (cmbCategoria.SelectedIndex <= 0)
            {
                MessageBox.Show("Selecione uma categoria", "Validação",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                return;
            }

            var categoriaIdx = cmbCategoria.SelectedIndex - 1;
            var categoriaId = _categorias[categoriaIdx].Id;

            if (_gameExistente == null)
            {
                GameDto = new CreateGameDto
                {
                    Title = txtTitulo.Text.Trim(),
                    Description = txtdescricao.Text.Trim(),
                    RealeaseYear = ano,
                    CategoryId = categoriaId,
                    CoverImageUrl = txtCoverUrl.Text.Trim(),
                    IsFeatured = chkDestaque.Checked
                };

            }
            else
            {
                UpdateDto = new UpdateGameDto
                {
                    Title = txtTitulo.Text.Trim(),
                    Description = txtdescricao.Text.Trim(),
                    RealeaseYear = ano,
                    CategoryId = categoriaId,
                    CoverImageUrl = txtCoverUrl.Text.Trim(),
                    IsFeatured = chkDestaque.Checked
                };

            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }


}

