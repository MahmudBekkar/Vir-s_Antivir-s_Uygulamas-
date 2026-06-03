namespace RegistrySecurityMonitor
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
            this.lblResult = new System.Windows.Forms.Label();
            this.btnAddThreat = new System.Windows.Forms.Button();
            this.btnCheckSystem = new System.Windows.Forms.Button();
            this.btnRemoveThreat = new System.Windows.Forms.Button();
            this.txtHistory = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Location = new System.Drawing.Point(34, 58);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(91, 16);
            this.lblResult.TabIndex = 0;
            this.lblResult.Text = "Status: Ready";
            this.lblResult.Click += new System.EventHandler(this.lblResult_Click);
            // 
            // btnAddThreat
            // 
            this.btnAddThreat.Location = new System.Drawing.Point(27, 165);
            this.btnAddThreat.Name = "btnAddThreat";
            this.btnAddThreat.Size = new System.Drawing.Size(184, 46);
            this.btnAddThreat.TabIndex = 1;
            this.btnAddThreat.Text = "Add Threat";
            this.btnAddThreat.UseVisualStyleBackColor = true;
            this.btnAddThreat.Click += new System.EventHandler(this.btnAddThreat_Click);
            // 
            // btnCheckSystem
            // 
            this.btnCheckSystem.Location = new System.Drawing.Point(27, 240);
            this.btnCheckSystem.Name = "btnCheckSystem";
            this.btnCheckSystem.Size = new System.Drawing.Size(184, 46);
            this.btnCheckSystem.TabIndex = 2;
            this.btnCheckSystem.Text = "Check System";
            this.btnCheckSystem.UseVisualStyleBackColor = true;
            this.btnCheckSystem.Click += new System.EventHandler(this.btnCheckSystem_Click);
            // 
            // btnRemoveThreat
            // 
            this.btnRemoveThreat.Location = new System.Drawing.Point(27, 325);
            this.btnRemoveThreat.Name = "btnRemoveThreat";
            this.btnRemoveThreat.Size = new System.Drawing.Size(184, 46);
            this.btnRemoveThreat.TabIndex = 3;
            this.btnRemoveThreat.Text = "Remove Threat";
            this.btnRemoveThreat.UseVisualStyleBackColor = true;
            this.btnRemoveThreat.Click += new System.EventHandler(this.btnRemoveThreat_Click);
            // 
            // txtHistory
            // 
            this.txtHistory.Location = new System.Drawing.Point(242, 101);
            this.txtHistory.Multiline = true;
            this.txtHistory.Name = "txtHistory";
            this.txtHistory.ReadOnly = true;
            this.txtHistory.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtHistory.Size = new System.Drawing.Size(427, 317);
            this.txtHistory.TabIndex = 4;
            this.txtHistory.TextChanged += new System.EventHandler(this.txtHistory_TextChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(761, 499);
            this.Controls.Add(this.txtHistory);
            this.Controls.Add(this.btnRemoveThreat);
            this.Controls.Add(this.btnCheckSystem);
            this.Controls.Add(this.btnAddThreat);
            this.Controls.Add(this.lblResult);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Button btnAddThreat;
        private System.Windows.Forms.Button btnCheckSystem;
        private System.Windows.Forms.Button btnRemoveThreat;
        private System.Windows.Forms.TextBox txtHistory;
    }
}

