namespace WindowsFormsAppArrays
{
    partial class FormPart3
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelNav;
        private System.Windows.Forms.Button btnNavPart1;
        private System.Windows.Forms.Button btnNavPart2;
        private System.Windows.Forms.Button btnNavPart3;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.Label lblResult;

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
            this.txtMessage = new System.Windows.Forms.TextBox();
            this.btnCheck = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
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
            this.lblTitle.Size = new System.Drawing.Size(267, 21);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Part 3: Check \"hello\" in Message";
            // 
            // txtMessage
            // 
            this.txtMessage.Location = new System.Drawing.Point(24, 95);
            this.txtMessage.Name = "txtMessage";
            // NOTE: .NET Framework TextBox has no PlaceholderText property; we set placeholder in code-behind with Win32 cue banner.
            this.txtMessage.Size = new System.Drawing.Size(360, 23);
            this.txtMessage.TabIndex = 2;
            // 
            // btnCheck
            // 
            this.btnCheck.Location = new System.Drawing.Point(24, 130);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(120, 30);
            this.btnCheck.TabIndex = 3;
            this.btnCheck.Text = "Check";
            this.btnCheck.UseVisualStyleBackColor = true;
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblResult.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblResult.Location = new System.Drawing.Point(24, 170);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(16, 19);
            this.lblResult.TabIndex = 4;
            this.lblResult.Text = "—";
            // 
            // FormPart3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 220);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnCheck);
            this.Controls.Add(this.txtMessage);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.panelNav);
            this.Name = "FormPart3";
            this.Text = "Part 3";
            this.panelNav.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}