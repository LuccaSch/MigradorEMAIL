using System.Drawing;
using System.Windows.Forms;

namespace MigradorEMLApp
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.progressBarConversor = new System.Windows.Forms.ProgressBar();
            this.textBoxOrigen = new System.Windows.Forms.TextBox();
            this.textBoxDestino = new System.Windows.Forms.TextBox();
            this.labelOringen = new System.Windows.Forms.Label();
            this.labelDestino = new System.Windows.Forms.Label();
            this.buttonBuscarOrigen = new System.Windows.Forms.Button();
            this.buttonBuscarDestino = new System.Windows.Forms.Button();
            this.buttonConvertir = new System.Windows.Forms.Button();
            this.comboBoxTipoConversion = new System.Windows.Forms.ComboBox();
            this.labelTipoConversion = new System.Windows.Forms.Label();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.Titulo = new System.Windows.Forms.Label();
            this.labelErrors = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // progressBarConversor
            // 
            this.progressBarConversor.Location = new System.Drawing.Point(61, 335);
            this.progressBarConversor.Name = "progressBarConversor";
            this.progressBarConversor.Size = new System.Drawing.Size(570, 20);
            this.progressBarConversor.TabIndex = 9;
            // 
            // textBoxOrigen
            // 
            this.textBoxOrigen.Location = new System.Drawing.Point(61, 102);
            this.textBoxOrigen.Name = "textBoxOrigen";
            this.textBoxOrigen.Size = new System.Drawing.Size(520, 23);
            this.textBoxOrigen.TabIndex = 1;
            // 
            // textBoxDestino
            // 
            this.textBoxDestino.Location = new System.Drawing.Point(61, 182);
            this.textBoxDestino.Name = "textBoxDestino";
            this.textBoxDestino.Size = new System.Drawing.Size(520, 23);
            this.textBoxDestino.TabIndex = 4;
            // 
            // labelOringen
            // 
            this.labelOringen.AutoSize = true;
            this.labelOringen.Location = new System.Drawing.Point(61, 82);
            this.labelOringen.Name = "labelOringen";
            this.labelOringen.Size = new System.Drawing.Size(87, 15);
            this.labelOringen.TabIndex = 0;
            this.labelOringen.Text = "Carpeta Origen";
            // 
            // labelDestino
            // 
            this.labelDestino.AutoSize = true;
            this.labelDestino.Location = new System.Drawing.Point(61, 162);
            this.labelDestino.Name = "labelDestino";
            this.labelDestino.Size = new System.Drawing.Size(91, 15);
            this.labelDestino.TabIndex = 3;
            this.labelDestino.Text = "Carpeta Destino";
            // 
            // buttonBuscarOrigen
            // 
            this.buttonBuscarOrigen.BackColor = System.Drawing.Color.White;
            this.buttonBuscarOrigen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonBuscarOrigen.FlatAppearance.BorderSize = 0;
            this.buttonBuscarOrigen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBuscarOrigen.Location = new System.Drawing.Point(591, 100);
            this.buttonBuscarOrigen.Name = "buttonBuscarOrigen";
            this.buttonBuscarOrigen.Size = new System.Drawing.Size(40, 27);
            this.buttonBuscarOrigen.TabIndex = 2;
            this.buttonBuscarOrigen.Text = "📂";
            this.buttonBuscarOrigen.UseVisualStyleBackColor = false;
            this.buttonBuscarOrigen.Click += new System.EventHandler(this.ButtonBuscarOrigen_Click);
            // 
            // buttonBuscarDestino
            // 
            this.buttonBuscarDestino.BackColor = System.Drawing.Color.White;
            this.buttonBuscarDestino.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonBuscarDestino.FlatAppearance.BorderSize = 0;
            this.buttonBuscarDestino.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBuscarDestino.Location = new System.Drawing.Point(591, 180);
            this.buttonBuscarDestino.Name = "buttonBuscarDestino";
            this.buttonBuscarDestino.Size = new System.Drawing.Size(40, 27);
            this.buttonBuscarDestino.TabIndex = 5;
            this.buttonBuscarDestino.Text = "📂";
            this.buttonBuscarDestino.UseVisualStyleBackColor = false;
            this.buttonBuscarDestino.Click += new System.EventHandler(this.ButtonBuscarDestino_Click);
            // 
            // buttonConvertir
            // 
            this.buttonConvertir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.buttonConvertir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonConvertir.FlatAppearance.BorderSize = 0;
            this.buttonConvertir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonConvertir.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.buttonConvertir.ForeColor = System.Drawing.Color.White;
            this.buttonConvertir.Location = new System.Drawing.Point(469, 257);
            this.buttonConvertir.Name = "buttonConvertir";
            this.buttonConvertir.Size = new System.Drawing.Size(162, 28);
            this.buttonConvertir.TabIndex = 8;
            this.buttonConvertir.Text = "INICIAR CONVERSIÓN";
            this.buttonConvertir.UseVisualStyleBackColor = false;
            this.buttonConvertir.Click += new System.EventHandler(this.ButtonConvertir_Click);
            // 
            // comboBoxTipoConversion
            // 
            this.comboBoxTipoConversion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxTipoConversion.Items.AddRange(new object[] {
            "EML → PST"});
            this.comboBoxTipoConversion.Location = new System.Drawing.Point(61, 262);
            this.comboBoxTipoConversion.Name = "comboBoxTipoConversion";
            this.comboBoxTipoConversion.Size = new System.Drawing.Size(250, 23);
            this.comboBoxTipoConversion.TabIndex = 7;
            // 
            // labelTipoConversion
            // 
            this.labelTipoConversion.AutoSize = true;
            this.labelTipoConversion.Location = new System.Drawing.Point(61, 242);
            this.labelTipoConversion.Name = "labelTipoConversion";
            this.labelTipoConversion.Size = new System.Drawing.Size(109, 15);
            this.labelTipoConversion.TabIndex = 6;
            this.labelTipoConversion.Text = "Tipo de Conversión";
            // 
            // Titulo
            // 
            this.Titulo.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.Titulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.Titulo.Location = new System.Drawing.Point(61, 22);
            this.Titulo.Name = "Titulo";
            this.Titulo.Size = new System.Drawing.Size(570, 40);
            this.Titulo.TabIndex = 10;
            this.Titulo.Text = "Migrador de Correos";
            this.Titulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelErrors
            // 
            this.labelErrors.AutoSize = true;
            this.labelErrors.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelErrors.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelErrors.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.labelErrors.Location = new System.Drawing.Point(57, 375);
            this.labelErrors.Name = "labelErrors";
            this.labelErrors.Size = new System.Drawing.Size(0, 19);
            this.labelErrors.TabIndex = 11;
            this.labelErrors.Click += new System.EventHandler(this.LabelErrors_Click);
            // 
            // MainForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(720, 420);
            this.Controls.Add(this.labelErrors);
            this.Controls.Add(this.Titulo);
            this.Controls.Add(this.labelOringen);
            this.Controls.Add(this.textBoxOrigen);
            this.Controls.Add(this.buttonBuscarOrigen);
            this.Controls.Add(this.labelDestino);
            this.Controls.Add(this.textBoxDestino);
            this.Controls.Add(this.buttonBuscarDestino);
            this.Controls.Add(this.labelTipoConversion);
            this.Controls.Add(this.comboBoxTipoConversion);
            this.Controls.Add(this.buttonConvertir);
            this.Controls.Add(this.progressBarConversor);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Migrador de Correos";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ProgressBar progressBarConversor;
        private System.Windows.Forms.TextBox textBoxOrigen;
        private System.Windows.Forms.TextBox textBoxDestino;
        private System.Windows.Forms.Label labelOringen;
        private System.Windows.Forms.Label labelDestino;
        private System.Windows.Forms.Button buttonBuscarOrigen;
        private System.Windows.Forms.Button buttonBuscarDestino;
        private System.Windows.Forms.Button buttonConvertir;
        private System.Windows.Forms.ComboBox comboBoxTipoConversion;
        private System.Windows.Forms.Label labelTipoConversion;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private Label Titulo;
        private Label labelErrors;
    }
}