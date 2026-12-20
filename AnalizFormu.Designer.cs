namespace ArticleGraphAnalysisApp
{
    partial class AnalizFormu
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.btnResetColor = new System.Windows.Forms.Button();
            this.btnBetweenness = new System.Windows.Forms.Button();
            this.btnKCore = new System.Windows.Forms.Button();
            this.txtKValue = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblStats = new System.Windows.Forms.Label();
            this.pnlCanvas = new System.Windows.Forms.Panel();
            this.pbSubGraph = new System.Windows.Forms.PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.pnlCanvas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbSubGraph)).BeginInit();
            this.SuspendLayout();
            //
            // panel1
            //
            this.panel1.BackColor = System.Drawing.SystemColors.ControlLight;
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.btnResetColor);
            this.panel1.Controls.Add(this.btnBetweenness);
            this.panel1.Controls.Add(this.btnKCore);
            this.panel1.Controls.Add(this.txtKValue);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.lblStats);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(176, 661);
            this.panel1.TabIndex = 0;
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(0, 475);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(148, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "- - - - - - - - - - - - - - - - - - - - - - - -";
            //
            // btnResetColor
            //
            this.btnResetColor.Location = new System.Drawing.Point(6, 614);
            this.btnResetColor.Name = "btnResetColor";
            this.btnResetColor.Size = new System.Drawing.Size(104, 23);
            this.btnResetColor.TabIndex = 5;
            this.btnResetColor.Text = "Renkleri Sıfırla";
            this.btnResetColor.UseVisualStyleBackColor = true;
            this.btnResetColor.Click += new System.EventHandler(this.btnResetColor_Click);
            //
            // btnBetweenness
            //
            this.btnBetweenness.Location = new System.Drawing.Point(0, 491);
            this.btnBetweenness.Name = "btnBetweenness";
            this.btnBetweenness.Size = new System.Drawing.Size(134, 23);
            this.btnBetweenness.TabIndex = 4;
            this.btnBetweenness.Text = "Merkezilik Hesapla";
            this.btnBetweenness.UseVisualStyleBackColor = true;
            this.btnBetweenness.Click += new System.EventHandler(this.btnBetweenness_Click);
            //
            // btnKCore
            //
            this.btnKCore.Location = new System.Drawing.Point(0, 572);
            this.btnKCore.Name = "btnKCore";
            this.btnKCore.Size = new System.Drawing.Size(146, 23);
            this.btnKCore.TabIndex = 3;
            this.btnKCore.Text = "K-Core Filtrele";
            this.btnKCore.UseVisualStyleBackColor = true;
            this.btnKCore.Click += new System.EventHandler(this.btnKCore_Click);
            //
            // txtKValue
            //
            this.txtKValue.Location = new System.Drawing.Point(3, 546);
            this.txtKValue.Name = "txtKValue";
            this.txtKValue.Size = new System.Drawing.Size(30, 20);
            this.txtKValue.TabIndex = 2;
            this.txtKValue.Text = "2";
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 530);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "K Değeri:";
            //
            // lblStats
            //
            this.lblStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStats.Location = new System.Drawing.Point(0, 0);
            this.lblStats.Name = "lblStats";
            this.lblStats.Size = new System.Drawing.Size(176, 661);
            this.lblStats.TabIndex = 0;
            this.lblStats.Text = "label1";
            //
            // pnlCanvas
            //
            this.pnlCanvas.AutoScroll = true;
            this.pnlCanvas.Controls.Add(this.pbSubGraph);
            this.pnlCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCanvas.Location = new System.Drawing.Point(176, 0);
            this.pnlCanvas.Name = "pnlCanvas";
            this.pnlCanvas.Size = new System.Drawing.Size(808, 661);
            this.pnlCanvas.TabIndex = 1;
            //
            // pbSubGraph
            //
            this.pbSubGraph.Location = new System.Drawing.Point(42, 42);
            this.pbSubGraph.Name = "pbSubGraph";
            this.pbSubGraph.Size = new System.Drawing.Size(100, 50);
            this.pbSubGraph.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pbSubGraph.TabIndex = 0;
            this.pbSubGraph.TabStop = false;
            //
            // label3
            //
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(-2, 598);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(148, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "- - - - - - - - - - - - - - - - - - - - - - - -";
            //
            // label4
            //
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(3, 517);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(148, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "- - - - - - - - - - - - - - - - - - - - - - - -";
            //
            // AnalizFormu
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 661);
            this.Controls.Add(this.pnlCanvas);
            this.Controls.Add(this.panel1);
            this.Name = "AnalizFormu";
            this.Text = "AnalizFormu";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlCanvas.ResumeLayout(false);
            this.pnlCanvas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbSubGraph)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.Panel pnlCanvas;
        private System.Windows.Forms.PictureBox pbSubGraph;
        private System.Windows.Forms.Button btnBetweenness;
        private System.Windows.Forms.Button btnKCore;
        private System.Windows.Forms.TextBox txtKValue;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnResetColor;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
    }
}
