using System.Diagnostics;

namespace SlicerSelector
{
    public partial class Form1 : Form
    {
        private readonly TextBox _defaultSlicerPath = new();
        private readonly DataGridView _rulesGrid = new();

        public Form1()
        {
            InitializeComponent();
            Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            Text = "Slicer Selector - Configuração";
            ClientSize = new Size(850, 600);
            MinimumSize = new Size(850, 450);
            StartPosition = FormStartPosition.CenterScreen;
            BuildInterface();
            LoadSettings();
        }

        private void BuildInterface()
        {
            var title = new Label
            {
                Text = "Seleção de slicer para arquivos .3mf",
                Font = new Font(Font, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 18)
            };
            Controls.Add(title);

            Controls.Add(new Label
            {
                Text = "Slicer padrão (Creality Print):",
                AutoSize = true,
                Location = new Point(20, 62)
            });

            _defaultSlicerPath.SetBounds(20, 85, 690, 27);
            _defaultSlicerPath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(_defaultSlicerPath);

            var browseDefault = new Button { Text = "Procurar...", Location = new Point(720, 84), Size = new Size(110, 29) };
            browseDefault.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            browseDefault.Click += (_, _) => BrowseExecutable(_defaultSlicerPath);
            Controls.Add(browseDefault);

            Controls.Add(new Label
            {
                Text = "Regras por sufixo do nome (ex.: arquivo_KobraX.3mf). Regras sem executável configurado usam o padrão.",
                AutoSize = true,
                Location = new Point(20, 132)
            });

            _rulesGrid.SetBounds(20, 158, 810, 250);
            _rulesGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _rulesGrid.AllowUserToAddRows = false;
            _rulesGrid.AllowUserToDeleteRows = false;
            _rulesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _rulesGrid.RowHeadersVisible = false;
            _rulesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _rulesGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Suffix", HeaderText = "Sufixo", FillWeight = 30 });
            _rulesGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "ExecutablePath", HeaderText = "Caminho do executável", FillWeight = 70 });
            Controls.Add(_rulesGrid);

            var addRule = new Button { Text = "Adicionar sufixo", Location = new Point(20, 420), Size = new Size(120, 32) };
            addRule.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            addRule.Click += (_, _) => _rulesGrid.Rows.Add("", "");
            Controls.Add(addRule);

            var removeRule = new Button { Text = "Remover selecionado", Location = new Point(152, 420), Size = new Size(140, 32) };
            removeRule.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            removeRule.Click += (_, _) => RemoveSelectedRule();
            Controls.Add(removeRule);

            var browseRule = new Button { Text = "Procurar executável...", Location = new Point(304, 420), Size = new Size(155, 32) };
            browseRule.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            browseRule.Click += (_, _) => BrowseSelectedRuleExecutable();
            Controls.Add(browseRule);

            var register = new Button { Text = "Registrar .3mf", Location = new Point(471, 420), Size = new Size(125, 32) };
            register.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            register.Click += RegisterApplication;
            Controls.Add(register);

            var unregister = new Button { Text = "Remover associação", Location = new Point(608, 420), Size = new Size(140, 32) };
            unregister.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            unregister.Click += RemoveApplicationRegistration;
            Controls.Add(unregister);

            var save = new Button { Text = "Salvar", Location = new Point(760, 420), Size = new Size(65, 32) };
            save.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            save.Click += SaveSettings;
            Controls.Add(save);

            var settingsPath = new Label
            {
                Text = $"Configuração: {SettingsStore.SettingsPath}",
                AutoEllipsis = true,
                Location = new Point(20, 550),
                Size = new Size(810, 24),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            Controls.Add(settingsPath);
        }

        private void LoadSettings()
        {
            try
            {
                var settings = SettingsStore.Load();
                _defaultSlicerPath.Text = settings.DefaultSlicerPath;
                _rulesGrid.Rows.Clear();
                foreach (var rule in settings.Rules)
                    _rulesGrid.Rows.Add(rule.Suffix, rule.ExecutablePath);
            }
            catch (Exception exception)
            {
                MessageBox.Show($"Não foi possível carregar a configuração.\n\n{exception.Message}",
                    "Slicer Selector", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveSettings(object? sender, EventArgs e)
        {
            try
            {
                _rulesGrid.EndEdit();
                var rules = new List<SuffixRule>();
                var suffixes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                foreach (DataGridViewRow row in _rulesGrid.Rows)
                {
                    var suffix = Convert.ToString(row.Cells["Suffix"].Value)?.Trim() ?? string.Empty;
                    var path = Convert.ToString(row.Cells["ExecutablePath"].Value)?.Trim() ?? string.Empty;
                    if (suffix.Length == 0 && path.Length == 0)
                        continue;
                    if (suffix.Length == 0)
                        throw new InvalidOperationException("Informe um sufixo para cada executável configurado.");
                    if (!suffixes.Add(suffix))
                        throw new InvalidOperationException($"O sufixo {suffix} está duplicado.");

                    rules.Add(new SuffixRule { Suffix = suffix, ExecutablePath = path });
                }

                SettingsStore.Save(new AppSettings
                {
                    DefaultSlicerPath = _defaultSlicerPath.Text.Trim(),
                    Rules = rules
                });
                MessageBox.Show("Configuração salva.", "Slicer Selector", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                MessageBox.Show($"Não foi possível salvar a configuração.\n\n{exception.Message}",
                    "Slicer Selector", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RegisterApplication(object? sender, EventArgs e)
        {
            try
            {
                FileRouter.RegisterForThreeMf();
                Process.Start(new ProcessStartInfo("ms-settings:defaultapps") { UseShellExecute = true });
                MessageBox.Show(
                    "O Slicer Selector foi registrado como opção de abertura. Em Aplicativos padrão, escolha-o para a extensão .3mf para torná-lo o padrão.",
                    "Slicer Selector", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                MessageBox.Show($"Não foi possível registrar o programa.\n\n{exception.Message}",
                    "Slicer Selector", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RemoveApplicationRegistration(object? sender, EventArgs e)
        {
            var confirmation = MessageBox.Show(
                "Remover o Slicer Selector da lista de opções de abertura para arquivos .3mf? A associação padrão atual do Windows não será alterada.",
                "Remover associação .3mf", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirmation != DialogResult.Yes)
                return;

            try
            {
                FileRouter.RemoveThreeMfRegistration();
                MessageBox.Show("O registro do Slicer Selector para .3mf foi removido.",
                    "Slicer Selector", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                MessageBox.Show($"Não foi possível remover o registro.\n\n{exception.Message}",
                    "Slicer Selector", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BrowseExecutable(TextBox target)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Selecione o executável do slicer",
                Filter = "Aplicativos (*.exe)|*.exe|Todos os arquivos (*.*)|*.*",
                CheckFileExists = true
            };
            if (dialog.ShowDialog(this) == DialogResult.OK)
                target.Text = dialog.FileName;
        }

        private void BrowseSelectedRuleExecutable()
        {
            if (_rulesGrid.CurrentRow is null)
            {
                MessageBox.Show("Selecione uma regra primeiro.", "Slicer Selector", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new OpenFileDialog
            {
                Title = "Selecione o executável do slicer",
                Filter = "Aplicativos (*.exe)|*.exe|Todos os arquivos (*.*)|*.*",
                CheckFileExists = true
            };
            if (dialog.ShowDialog(this) == DialogResult.OK)
                _rulesGrid.CurrentRow.Cells["ExecutablePath"].Value = dialog.FileName;
        }

        private void RemoveSelectedRule()
        {
            if (_rulesGrid.CurrentRow is not null)
                _rulesGrid.Rows.Remove(_rulesGrid.CurrentRow);
        }
    }
}
