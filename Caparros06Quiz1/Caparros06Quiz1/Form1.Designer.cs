namespace WindowsFormsAppArrays
{
    partial class FormPart1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelNav;
        private System.Windows.Forms.Button btnNavPart1;
        private System.Windows.Forms.Button btnNavPart2;
        private System.Windows.Forms.Button btnNavPart3;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.ListBox lstNames;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelNav = new System.Windows.Forms.Panel();
            this.btnNavPart3 = new System.Windows.Forms.Button();
            this.btnNavPart2 = new System.Windows.Forms.Button();
            this.btnNavPart1 = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnShow = new System.Windows.Forms.Button();
            this.lstNames = new System.Windows.Forms.ListBox();
            this.panelNav.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelNav
            // 
            this.panelNav.BackColor = System.Drawing.Color.Gainsboro;
            this.panelNav.Controls.Add(this.btnNavPart3);
            this.panelNav.Controls.Add(this.btnNavPart2);
            this.panelNav.Controls.Add(this.btnNavPart1);
            this.panelNav.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelNav.Location = new System.Drawing.Point(0, 0);
            this.panelNav.Name = "panelNav";
            this.panelNav.Size = new System.Drawing.Size(420, 44);
            this.panelNav.TabIndex = 0;
            // 
            // btnNavPart3
            // 
            this.btnNavPart3.Location = new System.Drawing.Point(286, 8);
            this.btnNavPart3.Name = "btnNavPart3";
            this.btnNavPart3.Size = new System.Drawing.Size(110, 28);
            this.btnNavPart3.TabIndex = 2;
            this.btnNavPart3.Text = "Part 3";
            this.btnNavPart3.UseVisualStyleBackColor = true;
            this.btnNavPart3.Click += new System.EventHandler(this.btnNavPart3_Click);
            // 
            // btnNavPart2
            // 
            this.btnNavPart2.Location = new System.Drawing.Point(150, 8);
            this.btnNavPart2.Name = "btnNavPart2";
            this.btnNavPart2.Size = new System.Drawing.Size(110, 28);
            this.btnNavPart2.TabIndex = 1;
            this.btnNavPart2.Text = "Part 2";
            this.btnNavPart2.UseVisualStyleBackColor = true;
            this.btnNavPart2.Click += new System.EventHandler(this.btnNavPart2_Click);
            // 
            // btnNavPart1
            // 
            this.btnNavPart1.Location = new System.Drawing.Point(14, 8);
            this.btnNavPart1.Name = "btnNavPart1";
            this.btnNavPart1.Size = new System.Drawing.Size(110, 28);
            this.btnNavPart1.TabIndex = 0;
            this.btnNavPart1.Text = "Part 1";
            this.btnNavPart1.UseVisualStyleBackColor = true;
            this.btnNavPart1.Click += new System.EventHandler(this.btnNavPart1_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 60);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(244, 21);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Part 1: Classmates ";
            // 
            // btnShow
            // 
            this.btnShow.Location = new System.Drawing.Point(24, 95);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(120, 30);
            this.btnShow.TabIndex = 2;
            this.btnShow.Text = "Show Names";
            this.btnShow.UseVisualStyleBackColor = true;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // lstNames
            // 
            this.lstNames.FormattingEnabled = true;
            this.lstNames.ItemHeight = 15;
            this.lstNames.Location = new System.Drawing.Point(24, 140);
            this.lstNames.Name = "lstNames";
            this.lstNames.Size = new System.Drawing.Size(360, 124);
            this.lstNames.TabIndex = 3;
            // 
            // FormPart1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 290);
            this.Controls.Add(this.lstNames);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.panelNav);
            this.Name = "FormPart1";
            this.Text = "Part 1";
            this.panelNav.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}