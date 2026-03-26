namespace UsoAwait
{
    partial class Form1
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
            this.btProcessa = new System.Windows.Forms.Button();
            this.pbProcessoA = new System.Windows.Forms.ProgressBar();
            this.pbProcessoB = new System.Windows.Forms.ProgressBar();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btProcessa
            // 
            this.btProcessa.Location = new System.Drawing.Point(25, 35);
            this.btProcessa.Name = "btProcessa";
            this.btProcessa.Size = new System.Drawing.Size(278, 23);
            this.btProcessa.TabIndex = 0;
            this.btProcessa.Text = "Clique para executar tarefas assincronas";
            this.btProcessa.UseVisualStyleBackColor = true;
            this.btProcessa.Click += new System.EventHandler(this.btProcessa_Click);
            // 
            // pbProcessoA
            // 
            this.pbProcessoA.Location = new System.Drawing.Point(25, 96);
            this.pbProcessoA.Name = "pbProcessoA";
            this.pbProcessoA.Size = new System.Drawing.Size(430, 23);
            this.pbProcessoA.TabIndex = 1;
            // 
            // pbProcessoB
            // 
            this.pbProcessoB.Location = new System.Drawing.Point(25, 169);
            this.pbProcessoB.Name = "pbProcessoB";
            this.pbProcessoB.Size = new System.Drawing.Size(430, 23);
            this.pbProcessoB.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(25, 77);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Tarefa A...";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(25, 150);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Tarefa B...";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(489, 352);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pbProcessoB);
            this.Controls.Add(this.pbProcessoA);
            this.Controls.Add(this.btProcessa);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btProcessa;
        private System.Windows.Forms.ProgressBar pbProcessoA;
        private System.Windows.Forms.ProgressBar pbProcessoB;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}

