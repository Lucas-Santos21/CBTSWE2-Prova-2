
using Prova2.Desktop.Models;
using Prova2.Desktop.Services;
using System.Drawing;
using System.Windows.Forms;

namespace Prova2.Desktop.Forms
{
    public class UsuariosForm : Form
    {
        private readonly UsuarioApiService _servico;
        private List<UsuarioViewModel> _usuarios = new List<UsuarioViewModel>();

        private int? _idEmEdicao;

        private DataGridView dgvUsuarios = null!;
        private TextBox txtId = null!;
        private TextBox txtNome = null!;
        private TextBox txtSenha = null!;
        private CheckBox chkStatus = null!;
        private ComboBox cmbFiltro = null!;

        private Label lblModo = null!;
        private Button btnNovo = null!;
        private Button btnBuscar = null!;
        private Button btnSalvar = null!;
        private Button btnExcluir = null!;
        private Button btnCancelar = null!;
        private SplitContainer divisao = null!;

        public UsuariosForm()
        {
            _servico = new UsuarioApiService();

            Text = "Prova 2 - Gerenciamento de Usuários";
            Width = 1200;
            Height = 750;
            MinimumSize = new Size(1100, 650);
            StartPosition = FormStartPosition.CenterScreen;

            CriarComponentes();

            Shown += (sender, e) =>
            {
                divisao.Panel1MinSize = 400;
                divisao.Panel2MinSize = 390;

                divisao.SplitterDistance = divisao.Width - 420 - divisao.SplitterWidth;
            };

            Load += async (sender, e) => await CarregarUsuarios();
        }

        private void CriarComponentes()
        {
            Panel painelTitulo = new Panel
            {
                Dock = DockStyle.Top,
                Height = 75,
                Padding = new Padding(20, 15, 20, 10)
            };

            Label lblTitulo = new Label
            {
                Text = "Gerenciamento de Usuários",
                Dock = DockStyle.Left,
                Width = 500,
                Font = new Font("Arial", 18, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            painelTitulo.Controls.Add(lblTitulo);

            divisao = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                BorderStyle = BorderStyle.FixedSingle,
                SplitterWidth = 6
            };

            // PAINEL ESQUERDO: CONSULTA

            Panel painelFiltro = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                Padding = new Padding(10)
            };

            Label lblFiltro = new Label
            {
                Text = "Filtrar:",
                Left = 5,
                Top = 17,
                Width = 55
            };

            cmbFiltro = new ComboBox
            {
                Left = 60,
                Top = 12,
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbFiltro.Items.AddRange(new object[]
            {
                "Todos",
                "Ativos",
                "Inativos"
            });

            cmbFiltro.SelectedIndex = 0;
            cmbFiltro.SelectedIndexChanged += (sender, e) => AplicarFiltro();

            painelFiltro.Controls.AddRange(new Control[]
            {
                lblFiltro,
                cmbFiltro,
            });

            dgvUsuarios = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.CellSelect,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoGenerateColumns = true
            };

            dgvUsuarios.CellClick += (sender, e) =>
                dgvUsuarios.ClearSelection();

            divisao.Panel1.Controls.Add(dgvUsuarios);
            divisao.Panel1.Controls.Add(painelFiltro);

            // PAINEL DIREITO: FORMULÁRIO

            FlowLayoutPanel formulario = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(20)
            };

            lblModo = new Label
            {
                Text = "Novo usuário",
                Width = 350,
                Height = 35,
                Font = new Font("Arial", 15, FontStyle.Bold)
            };

            formulario.Controls.Add(lblModo);

            formulario.Controls.Add(CriarCampo(
                "Código do usuário",
                out txtId,
                350
            ));

            txtId.KeyDown += async (sender, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await BuscarUsuario();
                }
            };

            btnBuscar = new Button
            {
                Text = "Buscar usuário",
                Width = 350,
                Height = 35
            };

            btnBuscar.Click += async (sender, e) =>
                await BuscarUsuario();

            formulario.Controls.Add(btnBuscar);

            formulario.Controls.Add(CriarCampo(
                "Nome",
                out txtNome,
                350
            ));

            formulario.Controls.Add(CriarCampo(
                "Nova senha (opcional ao editar)",
                out txtSenha,
                350
            ));

            txtSenha.UseSystemPasswordChar = true;

            chkStatus = new CheckBox
            {
                Text = "Usuário ativo",
                Width = 350,
                Height = 35,
                Checked = true
            };

            formulario.Controls.Add(chkStatus);

            btnSalvar = new Button
            {
                Text = "Cadastrar usuário",
                Width = 350,
                Height = 40,
                BackColor = Color.LightGreen
            };

            btnSalvar.Click += async (sender, e) =>
                await SalvarUsuario();

            formulario.Controls.Add(btnSalvar);

            btnExcluir = new Button
            {
                Text = "Excluir usuário",
                Width = 350,
                Height = 35
            };

            btnExcluir.Click += async (sender, e) =>
                await ExcluirUsuario();

            formulario.Controls.Add(btnExcluir);

            btnNovo = new Button
            {
                Text = "Novo usuário",
                Width = 350,
                Height = 35
            };

            btnNovo.Click += (sender, e) => NovoUsuario();

            formulario.Controls.Add(btnNovo);

            btnCancelar = new Button
            {
                Text = "Cancelar / Limpar",
                Width = 350,
                Height = 35
            };

            btnCancelar.Click += (sender, e) => LimparFormulario();

            formulario.Controls.Add(btnCancelar);

            divisao.Panel2.Controls.Add(formulario);

            Controls.Add(divisao);
            Controls.Add(painelTitulo);

            LimparFormulario();
        }

        private Panel CriarCampo(
            string titulo,
            out TextBox campo,
            int largura)
        {
            Panel painel = new Panel
            {
                Width = largura,
                Height = 75
            };

            Label label = new Label
            {
                Text = titulo,
                Left = 0,
                Top = 5,
                Width = largura,
                Height = 22
            };

            campo = new TextBox
            {
                Left = 0,
                Top = 30,
                Width = largura - 15,
                Height = 30
            };

            painel.Controls.Add(label);
            painel.Controls.Add(campo);

            return painel;
        }

        private async Task CarregarUsuarios()
        {
            try
            {
                _usuarios = await _servico.Listar();

                AplicarFiltro();
            }
            catch (HttpRequestException)
            {
                MessageBox.Show(
                    "Não foi possível conectar à API. Verifique se ela está em execução.",
                    "Erro de conexão",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void AplicarFiltro()
        {
            List<UsuarioViewModel> filtrados = _usuarios;

            if (cmbFiltro.SelectedIndex == 1)
            {
                filtrados = _usuarios
                    .Where(u => u.Status)
                    .ToList();
            }
            else if (cmbFiltro.SelectedIndex == 2)
            {
                filtrados = _usuarios
                    .Where(u => !u.Status)
                    .ToList();
            }

            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = filtrados;

            DataGridViewColumn? colunaId = dgvUsuarios.Columns["Id"];
            DataGridViewColumn? colunaNome = dgvUsuarios.Columns["Nome"];
            DataGridViewColumn? colunaStatus = dgvUsuarios.Columns["Status"];

            if (colunaId != null)
            {
                colunaId.HeaderText = "Código";
            }

            if (colunaNome != null)
            {
                colunaNome.HeaderText = "Nome";
            }

            if (colunaStatus != null)
            {
                colunaStatus.HeaderText = "Ativo";
            }

            dgvUsuarios.ClearSelection();
        }

        private async Task BuscarUsuario()
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Informe um código válido.");
                return;
            }

            try
            {
                // Busca na lista atualizada da API.
                await CarregarUsuarios();

                UsuarioViewModel? usuario = _usuarios
                    .FirstOrDefault(u => u.Id == id);

                if (usuario == null)
                {
                    MessageBox.Show("Usuário não encontrado.");
                    return;
                }

                _idEmEdicao = usuario.Id;

                txtId.Text = usuario.Id.ToString();
                txtNome.Text = usuario.Nome;
                txtSenha.Clear();
                chkStatus.Checked = usuario.Status;

                lblModo.Text = "Editar usuário";
                btnSalvar.Text = "Salvar alterações";
                btnExcluir.Enabled = true;
                txtId.ReadOnly = true;
                btnBuscar.Enabled = false;
            }
            catch (HttpRequestException)
            {
                MessageBox.Show("Não foi possível consultar a API.");
            }
        }

        private async Task SalvarUsuario()
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Informe o nome do usuário.");
                return;
            }

            if (_idEmEdicao == null &&
                string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                MessageBox.Show("Informe uma senha para o novo usuário.");
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtSenha.Text) &&
                txtSenha.Text.Length < 8)
            {
                MessageBox.Show("A senha deve possuir pelo menos 8 caracteres.");
                return;
            }

            try
            {
                bool sucesso;

                if (_idEmEdicao == null)
                {
                    sucesso = await _servico.Cadastrar(
                        txtNome.Text.Trim(),
                        txtSenha.Text,
                        chkStatus.Checked
                    );
                }
                else
                {
                    sucesso = await _servico.Atualizar(
                        _idEmEdicao.Value,
                        txtNome.Text.Trim(),
                        txtSenha.Text,
                        chkStatus.Checked
                    );
                }

                if (!sucesso)
                {
                    MessageBox.Show(
                        "Não foi possível salvar. Confira os dados informados."
                    );
                    return;
                }

                MessageBox.Show("Operação realizada com sucesso!");

                LimparFormulario();
                await CarregarUsuarios();
            }
            catch (HttpRequestException)
            {
                MessageBox.Show("Não foi possível conectar à API.");
            }
        }

        private async Task ExcluirUsuario()
        {
            if (_idEmEdicao == null)
            {
                MessageBox.Show("Busque um usuário antes de excluí-lo.");
                return;
            }

            DialogResult confirmacao = MessageBox.Show(
                $"Deseja realmente excluir o usuário '{txtNome.Text}'?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirmacao != DialogResult.Yes)
            {
                return;
            }

            try
            {
                bool sucesso = await _servico.Excluir(
                    _idEmEdicao.Value
                );

                if (!sucesso)
                {
                    MessageBox.Show(
                        "Não foi possível excluir. Verifique se existem produtos vinculados a este usuário."
                    );
                    return;
                }

                MessageBox.Show("Usuário excluído com sucesso!");

                LimparFormulario();
                await CarregarUsuarios();
            }
            catch (HttpRequestException)
            {
                MessageBox.Show("Não foi possível conectar à API.");
            }
        }

        private void NovoUsuario()
        {
            LimparFormulario();
        }

        private void LimparFormulario()
        {
            _idEmEdicao = null;

            txtId.Clear();
            txtNome.Clear();
            txtSenha.Clear();

            txtId.ReadOnly = false;
            chkStatus.Checked = true;

            lblModo.Text = "Novo usuário";
            btnSalvar.Text = "Cadastrar usuário";

            btnExcluir.Enabled = false;
            btnBuscar.Enabled = true;

            dgvUsuarios.ClearSelection();

            txtNome.Focus();
        }
    }
}
