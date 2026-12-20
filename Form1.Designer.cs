namespace ArticleGraphAnalysisApp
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTotalCitations = new System.Windows.Forms.Label();
            this.lblMostCited = new System.Windows.Forms.Label();
            this.lblMostRef = new System.Windows.Forms.Label();
            this.lblTotalArticles = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnBetweenness = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtKValue = new System.Windows.Forms.TextBox();
            this.btnKCore = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btnReset = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.pbGraph = new System.Windows.Forms.PictureBox();
            this.pnlContainer = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbGraph)).BeginInit();
            this.pnlContainer.SuspendLayout();
            this.SuspendLayout();
            //
            // panel1
            //
            this.panel1.BackColor = System.Drawing.SystemColors.ControlLight;
            this.panel1.Controls.Add(this.flowLayoutPanel1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(145, 450);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            //
            // flowLayoutPanel1
            //
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.Controls.Add(this.lblTotalCitations);
            this.flowLayoutPanel1.Controls.Add(this.lblMostCited);
            this.flowLayoutPanel1.Controls.Add(this.lblMostRef);
            this.flowLayoutPanel1.Controls.Add(this.lblTotalArticles);
            this.flowLayoutPanel1.Controls.Add(this.label5);
            this.flowLayoutPanel1.Controls.Add(this.btnBetweenness);
            this.flowLayoutPanel1.Controls.Add(this.label1);
            this.flowLayoutPanel1.Controls.Add(this.label4);
            this.flowLayoutPanel1.Controls.Add(this.txtKValue);
            this.flowLayoutPanel1.Controls.Add(this.btnKCore);
            this.flowLayoutPanel1.Controls.Add(this.label2);
            this.flowLayoutPanel1.Controls.Add(this.btnReset);
            this.flowLayoutPanel1.Controls.Add(this.label6);
            this.flowLayoutPanel1.Controls.Add(this.txtSearch);
            this.flowLayoutPanel1.Controls.Add(this.btnSearch);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Padding = new System.Windows.Forms.Padding(10);
            this.flowLayoutPanel1.Size = new System.Drawing.Size(145, 450);
            this.flowLayoutPanel1.TabIndex = 2;
            this.flowLayoutPanel1.WrapContents = false;
            this.flowLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.flowLayoutPanel1_Paint);
            //
            // lblTotalCitations
            //
            this.lblTotalCitations.AutoSize = true;
            this.lblTotalCitations.Location = new System.Drawing.Point(13, 10);
            this.lblTotalCitations.Name = "lblTotalCitations";
            this.lblTotalCitations.Size = new System.Drawing.Size(72, 13);
            this.lblTotalCitations.TabIndex = 1;
            this.lblTotalCitations.Text = "Toplam Atıf: 0";
            this.lblTotalCitations.Click += new System.EventHandler(this.lblTotalCitations_Click);
            //
            // lblMostCited
            //
            this.lblMostCited.AutoSize = true;
            this.lblMostCited.Location = new System.Drawing.Point(13, 23);
            this.lblMostCited.Name = "lblMostCited";
            this.lblMostCited.Size = new System.Drawing.Size(93, 13);
            this.lblMostCited.TabIndex = 2;
            this.lblMostCited.Text = "En Çok Atıf Alan: -";
            //
            // lblMostRef
            //
            this.lblMostRef.AutoSize = true;
            this.lblMostRef.Location = new System.Drawing.Point(13, 36);
            this.lblMostRef.Name = "lblMostRef";
            this.lblMostRef.Size = new System.Drawing.Size(100, 13);
            this.lblMostRef.TabIndex = 3;
            this.lblMostRef.Text = "En Çok Atıf Veren: -";
            //
            // lblTotalArticles
            //
            this.lblTotalArticles.AutoSize = true;
            this.lblTotalArticles.Location = new System.Drawing.Point(13, 49);
            this.lblTotalArticles.Name = "lblTotalArticles";
            this.lblTotalArticles.Size = new System.Drawing.Size(92, 13);
            this.lblTotalArticles.TabIndex = 0;
            this.lblTotalArticles.Text = "Toplam Makale: 0";
            //
            // label5
            //
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(13, 62);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(118, 13);
            this.label5.TabIndex = 15;
            this.label5.Text = "- - - - - - - - - - - - - - - - - - -";
            //
            // btnBetweenness
            //
            this.btnBetweenness.Location = new System.Drawing.Point(13, 78);
            this.btnBetweenness.Name = "btnBetweenness";
            this.btnBetweenness.Size = new System.Drawing.Size(111, 23);
            this.btnBetweenness.TabIndex = 4;
            this.btnBetweenness.Text = "Merkezilik Hesapla (Analiz)";
            this.btnBetweenness.UseVisualStyleBackColor = true;
            this.btnBetweenness.Click += new System.EventHandler(this.btnBetweenness_Click);
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 104);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(118, 13);
            this.label1.TabIndex = 13;
            this.label1.Text = "- - - - - - - - - - - - - - - - - - -";
            //
            // label4
            //
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 117);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "K Değeri Giriniz:";
            //
            // txtKValue
            //
            this.txtKValue.BackColor = System.Drawing.SystemColors.ControlLight;
            this.txtKValue.Location = new System.Drawing.Point(13, 133);
            this.txtKValue.Name = "txtKValue";
            this.txtKValue.Size = new System.Drawing.Size(26, 20);
            this.txtKValue.TabIndex = 9;
            this.txtKValue.Text = "2";
            //
            // btnKCore
            //
            this.btnKCore.Location = new System.Drawing.Point(13, 159);
            this.btnKCore.Name = "btnKCore";
            this.btnKCore.Size = new System.Drawing.Size(115, 23);
            this.btnKCore.TabIndex = 10;
            this.btnKCore.Text = "K-Core Filtrele";
            this.btnKCore.UseVisualStyleBackColor = true;
            this.btnKCore.Click += new System.EventHandler(this.btnKCore_Click);
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 185);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(118, 13);
            this.label2.TabIndex = 14;
            this.label2.Text = "- - - - - - - - - - - - - - - - - - -";
            //
            // btnReset
            //
            this.btnReset.ForeColor = System.Drawing.Color.OrangeRed;
            this.btnReset.Location = new System.Drawing.Point(13, 201);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(75, 23);
            this.btnReset.TabIndex = 12;
            this.btnReset.Text = "Grafiği Sıfırla";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            //
            // label6
            //
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(13, 227);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(118, 13);
            this.label6.TabIndex = 16;
            this.label6.Text = "- - - - - - - - - - - - - - - - - - -";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            //
            // txtSearch
            //
            this.txtSearch.Location = new System.Drawing.Point(13, 243);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(100, 20);
            this.txtSearch.TabIndex = 17;
            //
            // btnSearch
            //
            this.btnSearch.Location = new System.Drawing.Point(13, 269);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 23);
            this.btnSearch.TabIndex = 18;
            this.btnSearch.Text = "Ara";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            //
            // pbGraph
            //
            this.pbGraph.Location = new System.Drawing.Point(12, 13);
            this.pbGraph.Name = "pbGraph";
            this.pbGraph.Size = new System.Drawing.Size(631, 420);
            this.pbGraph.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pbGraph.TabIndex = 1;
            this.pbGraph.TabStop = false;
            this.pbGraph.Click += new System.EventHandler(this.pbGraph_Click);
            this.pbGraph.Paint += new System.Windows.Forms.PaintEventHandler(this.pbGraph_Paint);
            this.pbGraph.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pbGraph_MouseClick);
            this.pbGraph.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pbGraph_MouseMove);
            //
            // pnlContainer
            //
            this.pnlContainer.AutoScroll = true;
            this.pnlContainer.Controls.Add(this.pbGraph);
            this.pnlContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContainer.Location = new System.Drawing.Point(145, 0);
            this.pnlContainer.Name = "pnlContainer";
            this.pnlContainer.Size = new System.Drawing.Size(655, 450);
            this.pnlContainer.TabIndex = 2;
            this.pnlContainer.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlContainer_Paint);
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlContainer);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbGraph)).EndInit();
            this.pnlContainer.ResumeLayout(false);
            this.pnlContainer.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblMostRef;
        private System.Windows.Forms.Label lblMostCited;
        private System.Windows.Forms.Label lblTotalCitations;
        private System.Windows.Forms.Label lblTotalArticles;
        private System.Windows.Forms.PictureBox pbGraph;
        private System.Windows.Forms.Panel pnlContainer;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnBetweenness;
        private System.Windows.Forms.Button btnKCore;
        private System.Windows.Forms.TextBox txtKValue;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
    }
}
