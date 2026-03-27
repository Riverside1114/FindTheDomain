namespace FindTheDomain
{
    partial class MainFrame
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            this.UseLessLabel1 = new System.Windows.Forms.Label();
            this.FindButton = new System.Windows.Forms.Button();
            this.DomainChoose = new System.Windows.Forms.TextBox();
            this.UseLessLabel2 = new System.Windows.Forms.Label();
            this.Subdomains = new System.Windows.Forms.ListBox();
            this.howmuchBar1 = new System.Windows.Forms.ProgressBar();
            this.UseLessLinkLabel1 = new System.Windows.Forms.LinkLabel();
            this.maxRequest1 = new System.Windows.Forms.NumericUpDown();
            this.UseLessLabel3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.maxRequest1)).BeginInit();
            this.SuspendLayout();
            // 
            // UseLessLabel1
            // 
            this.UseLessLabel1.AutoSize = true;
            this.UseLessLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UseLessLabel1.Location = new System.Drawing.Point(225, 9);
            this.UseLessLabel1.Name = "UseLessLabel1";
            this.UseLessLabel1.Size = new System.Drawing.Size(320, 24);
            this.UseLessLabel1.TabIndex = 0;
            this.UseLessLabel1.Text = "FindTheDomain - Subdomain Finder";
            this.UseLessLabel1.Click += new System.EventHandler(this.UseLessLabel1_Click);
            // 
            // FindButton
            // 
            this.FindButton.Font = new System.Drawing.Font("Myanmar Text", 12.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FindButton.Location = new System.Drawing.Point(33, 405);
            this.FindButton.Name = "FindButton";
            this.FindButton.Size = new System.Drawing.Size(156, 33);
            this.FindButton.TabIndex = 1;
            this.FindButton.Text = "Find!";
            this.FindButton.UseVisualStyleBackColor = true;
            // 
            // DomainChoose
            // 
            this.DomainChoose.Location = new System.Drawing.Point(33, 374);
            this.DomainChoose.Name = "DomainChoose";
            this.DomainChoose.Size = new System.Drawing.Size(242, 20);
            this.DomainChoose.TabIndex = 2;
            // 
            // UseLessLabel2
            // 
            this.UseLessLabel2.AutoSize = true;
            this.UseLessLabel2.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UseLessLabel2.Location = new System.Drawing.Point(29, 352);
            this.UseLessLabel2.Name = "UseLessLabel2";
            this.UseLessLabel2.Size = new System.Drawing.Size(103, 19);
            this.UseLessLabel2.TabIndex = 4;
            this.UseLessLabel2.Text = "Main Domain";
            // 
            // Subdomains
            // 
            this.Subdomains.BackColor = System.Drawing.Color.AliceBlue;
            this.Subdomains.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Subdomains.FormattingEnabled = true;
            this.Subdomains.Location = new System.Drawing.Point(33, 60);
            this.Subdomains.Name = "Subdomains";
            this.Subdomains.Size = new System.Drawing.Size(452, 247);
            this.Subdomains.TabIndex = 5;
            this.Subdomains.SelectedIndexChanged += new System.EventHandler(this.Subdomains_SelectedIndexChanged);
            // 
            // howmuchBar1
            // 
            this.howmuchBar1.Location = new System.Drawing.Point(33, 317);
            this.howmuchBar1.Name = "howmuchBar1";
            this.howmuchBar1.Size = new System.Drawing.Size(452, 23);
            this.howmuchBar1.TabIndex = 6;
            this.howmuchBar1.Click += new System.EventHandler(this.progressBar1_Click);
            // 
            // UseLessLinkLabel1
            // 
            this.UseLessLinkLabel1.AutoSize = true;
            this.UseLessLinkLabel1.Font = new System.Drawing.Font("Microsoft New Tai Lue", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UseLessLinkLabel1.Location = new System.Drawing.Point(527, 426);
            this.UseLessLinkLabel1.Name = "UseLessLinkLabel1";
            this.UseLessLinkLabel1.Size = new System.Drawing.Size(271, 15);
            this.UseLessLinkLabel1.TabIndex = 7;
            this.UseLessLinkLabel1.TabStop = true;
            this.UseLessLinkLabel1.Text = "https://github.com/Riverside1114/FindTheDomain";
            // 
            // maxRequest1
            // 
            this.maxRequest1.Location = new System.Drawing.Point(495, 76);
            this.maxRequest1.Name = "maxRequest1";
            this.maxRequest1.Size = new System.Drawing.Size(120, 20);
            this.maxRequest1.TabIndex = 8;
            // 
            // UseLessLabel3
            // 
            this.UseLessLabel3.AutoSize = true;
            this.UseLessLabel3.Location = new System.Drawing.Point(491, 60);
            this.UseLessLabel3.Name = "UseLessLabel3";
            this.UseLessLabel3.Size = new System.Drawing.Size(124, 13);
            this.UseLessLabel3.TabIndex = 9;
            this.UseLessLabel3.Text = "Max Requests a Second";
            // 
            // MainFrame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DodgerBlue;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.UseLessLabel3);
            this.Controls.Add(this.maxRequest1);
            this.Controls.Add(this.UseLessLinkLabel1);
            this.Controls.Add(this.howmuchBar1);
            this.Controls.Add(this.Subdomains);
            this.Controls.Add(this.UseLessLabel2);
            this.Controls.Add(this.DomainChoose);
            this.Controls.Add(this.FindButton);
            this.Controls.Add(this.UseLessLabel1);
            this.Name = "MainFrame";
            this.Text = "FindTheDomain Subdomain Finder";
            ((System.ComponentModel.ISupportInitialize)(this.maxRequest1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label UseLessLabel1;
        private System.Windows.Forms.Button FindButton;
        private System.Windows.Forms.TextBox DomainChoose;
        private System.Windows.Forms.Label UseLessLabel2;
        private System.Windows.Forms.ListBox Subdomains;
        private System.Windows.Forms.ProgressBar howmuchBar1;
        private System.Windows.Forms.LinkLabel UseLessLinkLabel1;
        private System.Windows.Forms.NumericUpDown maxRequest1;
        private System.Windows.Forms.Label UseLessLabel3;
    }
}

