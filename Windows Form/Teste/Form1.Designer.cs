namespace Teste
{
    partial class Form1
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
            label1 = new Label();
            txtTexto = new TextBox();
            btnContar = new Button();
            lblResultado = new Label();
            btnSalvar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 40);
            label1.Name = "label1";
            label1.Size = new Size(83, 15);
            label1.TabIndex = 0;
            label1.Text = "Digite o texto: ";
            label1.Click += label1_Click;
            // 
            // txtTexto
            // 
            txtTexto.Location = new Point(12, 71);
            txtTexto.Multiline = true;
            txtTexto.Name = "txtTexto";
            txtTexto.Size = new Size(208, 23);
            txtTexto.TabIndex = 1;
            // 
            // btnContar
            // 
            btnContar.Location = new Point(12, 119);
            btnContar.Name = "btnContar";
            btnContar.Size = new Size(100, 23);
            btnContar.TabIndex = 2;
            btnContar.Text = "Contar Buracos";
            btnContar.UseVisualStyleBackColor = true;
            btnContar.Click += btnContar_Click;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(12, 175);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(59, 15);
            lblResultado.TabIndex = 3;
            lblResultado.Text = "Resultado";
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(12, 234);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(174, 23);
            btnSalvar.TabIndex = 4;
            btnSalvar.Text = "Salvar resultado em txt";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSalvar);
            Controls.Add(lblResultado);
            Controls.Add(btnContar);
            Controls.Add(txtTexto);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtTexto;
        private Button btnContar;
        private Label lblResultado;
        private Button btnSalvar;
    }
}
