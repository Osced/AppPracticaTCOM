namespace AppPracticaTCOM
{
    partial class Ventana
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelTitulo = new System.Windows.Forms.Label();
            this.buttonBuscar = new System.Windows.Forms.Button();
            this.richTextBoxBytes = new System.Windows.Forms.RichTextBox();
            this.textBoxRuta = new System.Windows.Forms.TextBox();
            this.buttonAnalisis = new System.Windows.Forms.Button();
            this.buttonComprimir = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelTitulo
            // 
            this.labelTitulo.AutoSize = true;
            this.labelTitulo.Location = new System.Drawing.Point(15, 20);
            this.labelTitulo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelTitulo.Name = "labelTitulo";
            this.labelTitulo.Size = new System.Drawing.Size(55, 15);
            this.labelTitulo.TabIndex = 0;
            this.labelTitulo.Text = "Práctica I";
            // 
            // buttonBuscar
            // 
            this.buttonBuscar.Location = new System.Drawing.Point(352, 43);
            this.buttonBuscar.Margin = new System.Windows.Forms.Padding(2);
            this.buttonBuscar.Name = "buttonBuscar";
            this.buttonBuscar.Size = new System.Drawing.Size(76, 23);
            this.buttonBuscar.TabIndex = 1;
            this.buttonBuscar.Text = "Buscar";
            this.buttonBuscar.UseVisualStyleBackColor = true;
            this.buttonBuscar.Click += new System.EventHandler(this.buttonBuscar_Click);
            // 
            // richTextBoxBytes
            // 
            this.richTextBoxBytes.Location = new System.Drawing.Point(18, 80);
            this.richTextBoxBytes.Margin = new System.Windows.Forms.Padding(2);
            this.richTextBoxBytes.Name = "richTextBoxBytes";
            this.richTextBoxBytes.ReadOnly = true;
            this.richTextBoxBytes.Size = new System.Drawing.Size(329, 178);
            this.richTextBoxBytes.TabIndex = 2;
            this.richTextBoxBytes.Text = "";
            // 
            // textBoxRuta
            // 
            this.textBoxRuta.Location = new System.Drawing.Point(18, 43);
            this.textBoxRuta.Name = "textBoxRuta";
            this.textBoxRuta.ReadOnly = true;
            this.textBoxRuta.Size = new System.Drawing.Size(329, 23);
            this.textBoxRuta.TabIndex = 3;
            // 
            // buttonAnalisis
            // 
            this.buttonAnalisis.Enabled = false;
            this.buttonAnalisis.Location = new System.Drawing.Point(353, 80);
            this.buttonAnalisis.Name = "buttonAnalisis";
            this.buttonAnalisis.Size = new System.Drawing.Size(75, 23);
            this.buttonAnalisis.TabIndex = 4;
            this.buttonAnalisis.Text = "Analizar";
            this.buttonAnalisis.UseVisualStyleBackColor = true;
            this.buttonAnalisis.Click += new System.EventHandler(this.buttonAnalisis_Click);
            // 
            // buttonComprimir
            // 
            this.buttonComprimir.Enabled = false;
            this.buttonComprimir.Location = new System.Drawing.Point(353, 165);
            this.buttonComprimir.Name = "buttonComprimir";
            this.buttonComprimir.Size = new System.Drawing.Size(75, 23);
            this.buttonComprimir.TabIndex = 5;
            this.buttonComprimir.Text = "Comprimir";
            this.buttonComprimir.UseVisualStyleBackColor = true;
            this.buttonComprimir.Click += new System.EventHandler(this.buttonComprimir_Click);
            // 
            // Ventana
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(493, 299);
            this.Controls.Add(this.buttonComprimir);
            this.Controls.Add(this.buttonAnalisis);
            this.Controls.Add(this.textBoxRuta);
            this.Controls.Add(this.richTextBoxBytes);
            this.Controls.Add(this.buttonBuscar);
            this.Controls.Add(this.labelTitulo);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Ventana";
            this.Text = "My App";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label labelTitulo;
        private Button buttonBuscar;
        private RichTextBox richTextBoxBytes;
        private TextBox textBoxRuta;
        private Button buttonAnalisis;
        private Button buttonComprimir;
    }
}