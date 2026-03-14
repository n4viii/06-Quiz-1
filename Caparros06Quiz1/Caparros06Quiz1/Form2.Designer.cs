namespace WindowsFormsAppArrays
{
    partial class FormPart2
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelNav;
        private System.Windows.Forms.Button btnNavPart1;
        private System.Windows.Forms.Button btnNavPart2;
        private System.Windows.Forms.Button btnNavPart3;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.DataGridView dgvArray;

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
            this.btnLoad = new System.Windows.Forms.Button();
            this.dgvArray = new System.Windows.Forms.DataGridView();
            this.panelNav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArray)).BeginInit();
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
            this.lblTitle.Size = new System.Drawing.Size(198, 21);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Part 2: 2D Array (A–F)";
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(24, 95);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(120, 30);
            this.btnLoad.TabIndex = 2;
            this.btnLoad.Text = "Load 2D Array";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // dgvArray
            // 
            this.dgvArray.AllowUserToAddRows = false;
            this.dgvArray.AllowUserToDeleteRows = false;
            this.dgvArray.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvArray.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvArray.Location = new System.Drawing.Point(24, 140);
            this.dgvArray.Name = "dgvArray";
            this.dgvArray.ReadOnly = true;
            this.dgvArray.RowTemplate.Height = 25;
            this.dgvArray.Size = new System.Drawing.Size(360, 124);
            this.dgvArray.TabIndex = 3;
            // 
            // FormPart2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 290);
            this.Controls.Add(this.dgvArray);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.panelNav);
            this.Name = "FormPart2";
            this.Text = "Part 2";
            this.panelNav.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvArray)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}