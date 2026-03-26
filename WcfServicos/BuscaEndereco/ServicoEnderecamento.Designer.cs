namespace BuscaEndereco
{
    partial class fmServicoEnderecamento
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
            this.btnPegar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txCEP = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txEndereco = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnPegar
            // 
            this.btnPegar.Location = new System.Drawing.Point(240, 149);
            this.btnPegar.Name = "btnPegar";
            this.btnPegar.Size = new System.Drawing.Size(111, 30);
            this.btnPegar.TabIndex = 2;
            this.btnPegar.Text = "Pegar endereço";
            this.btnPegar.UseVisualStyleBackColor = true;
            this.btnPegar.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(4, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Informe o CEP:";
            // 
            // txCEP
            // 
            this.txCEP.Location = new System.Drawing.Point(7, 30);
            this.txCEP.Name = "txCEP";
            this.txCEP.Size = new System.Drawing.Size(100, 20);
            this.txCEP.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 57);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Endereço:";
            // 
            // txEndereco
            // 
            this.txEndereco.Location = new System.Drawing.Point(7, 74);
            this.txEndereco.Multiline = true;
            this.txEndereco.Name = "txEndereco";
            this.txEndereco.ReadOnly = true;
            this.txEndereco.Size = new System.Drawing.Size(344, 69);
            this.txEndereco.TabIndex = 1;
            // 
            // fmServicoEnderecamento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(358, 187);
            this.Controls.Add(this.txEndereco);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txCEP);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnPegar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "fmServicoEnderecamento";
            this.Text = "Serviço de Endereçamento";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnPegar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txCEP;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txEndereco;
    }
}

