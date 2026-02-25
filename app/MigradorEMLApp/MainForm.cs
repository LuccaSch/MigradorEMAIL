using MigradorEml;
using MigradorEml.Contracts.Interfaces;
using MigradorEMLApp.Objects;
using MigradorEml.Model.DTO;
using MigradorEml.Model.Enum;
using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MigradorEMLApp
{
    public partial class MainForm : Form
    {
        private readonly UiLogger _logger;

        public MainForm()
        {
            InitializeComponent();

            _logger = new UiLogger();
            _logger.ErrorCountChanged += Logger_ErrorCountChanged;
        }

        #region Form Events

        private void MainForm_Load(object sender, EventArgs e)
        {
            comboBoxTipoConversion.SelectedIndex = 0;
            ResetErrorLabel();
        }

        #endregion

        #region Folder Selection

        private void ButtonBuscarOrigen_Click(object sender, EventArgs e)
        {
            folderBrowserDialog1.Description = "Seleccione la carpeta de origen";
            folderBrowserDialog1.SelectedPath =
                Directory.Exists(textBoxOrigen.Text) ? textBoxOrigen.Text : string.Empty;

            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
                textBoxOrigen.Text = folderBrowserDialog1.SelectedPath;
        }

        private void ButtonBuscarDestino_Click(object sender, EventArgs e)
        {
            folderBrowserDialog1.Description = "Seleccione la carpeta de destino";
            folderBrowserDialog1.SelectedPath =
                Directory.Exists(textBoxDestino.Text) ? textBoxDestino.Text : string.Empty;

            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
                textBoxDestino.Text = folderBrowserDialog1.SelectedPath;
        }

        #endregion

        #region Convert Button

        private async void ButtonConvertir_Click(object sender, EventArgs e)
        {
            try
            {
                ValidateInputs();

                string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
                string resultDir = Path.Combine(textBoxDestino.Text, timestamp);
                Directory.CreateDirectory(resultDir);

                _logger.NewLog(resultDir);
                ResetErrorLabel();

                buttonConvertir.Enabled = false;
                progressBarConversor.Value = 0;

                var progress = new UiProgressReporter(progressBarConversor);

                var migrationDto = new MigrationSpecificationDto(
                    textBoxOrigen.Text,
                    resultDir,
                    GetSelectedConversionType(),
                    _logger,
                    progress
                );

                var engine = new MigrationEngine();

                await Task.Run(() => engine.Run(migrationDto));

                MessageBox.Show(
                    "Conversión finalizada correctamente.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                buttonConvertir.Enabled = true;
            }
        }

        #endregion

        #region Validation

        private void ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(textBoxOrigen.Text))
                throw new InvalidOperationException("Debe seleccionar carpeta de origen.");

            if (!Directory.Exists(textBoxOrigen.Text))
                throw new InvalidOperationException("La carpeta de origen no existe.");

            if (string.IsNullOrWhiteSpace(textBoxDestino.Text))
                throw new InvalidOperationException("Debe seleccionar carpeta de destino.");

            if (!Directory.Exists(textBoxDestino.Text))
                throw new InvalidOperationException("La carpeta de destino no existe.");

            if (comboBoxTipoConversion.SelectedIndex < 0)
                throw new InvalidOperationException("Debe seleccionar un tipo de conversión.");
        }

        #endregion

        #region Conversion Type

        private ConversionTypeEnum GetSelectedConversionType()
        {
            switch (comboBoxTipoConversion.SelectedIndex)
            {
                case 0:
                    return ConversionTypeEnum.EmlToPst;

                default:
                    throw new NotSupportedException("Tipo de conversión no soportado.");
            }
        }

        #endregion

        #region Logger UI Updates

        private void Logger_ErrorCountChanged(object sender, int count)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateErrorLabel(count)));
                return;
            }

            UpdateErrorLabel(count);
        }

        private void UpdateErrorLabel(int count)
        {
            if (count > 0)
            {
                labelErrors.ForeColor = Color.Red;
                labelErrors.Text = string.Format("Hay {0} errores de conversión", count);
            }
            else
            {
                ResetErrorLabel();
            }
        }

        private void ResetErrorLabel()
        {
            labelErrors.ForeColor = Color.DarkSlateGray;
            labelErrors.Text = "[Logs]";
        }

        private void LabelErrors_Click(object sender, EventArgs e)
        {
            _logger.OpenLog();
        }

        #endregion

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
