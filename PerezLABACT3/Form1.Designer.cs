namespace PerezLABACT3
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
            this.btnReset = new System.Windows.Forms.Button();
            this.btnEvaluate = new System.Windows.Forms.Button();
            this.txtOutput = new System.Windows.Forms.RichTextBox();
            this.RiskLevel = new System.Windows.Forms.ListBox();
            this.Urgency = new System.Windows.Forms.ListBox();
            this.Importance = new System.Windows.Forms.ListBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtEstCost = new System.Windows.Forms.TextBox();
            this.txtBudget = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(599, 128);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(215, 69);
            this.btnReset.TabIndex = 27;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnEvaluate
            // 
            this.btnEvaluate.Location = new System.Drawing.Point(356, 128);
            this.btnEvaluate.Name = "btnEvaluate";
            this.btnEvaluate.Size = new System.Drawing.Size(215, 70);
            this.btnEvaluate.TabIndex = 26;
            this.btnEvaluate.Text = "Evaluate";
            this.btnEvaluate.UseVisualStyleBackColor = true;
            this.btnEvaluate.Click += new System.EventHandler(this.btnEvaluate_Click);
            // 
            // txtOutput
            // 
            this.txtOutput.Location = new System.Drawing.Point(22, 203);
            this.txtOutput.Name = "txtOutput";
            this.txtOutput.Size = new System.Drawing.Size(792, 191);
            this.txtOutput.TabIndex = 25;
            this.txtOutput.Text = "";
            // 
            // RiskLevel
            // 
            this.RiskLevel.FormattingEnabled = true;
            this.RiskLevel.Items.AddRange(new object[] {
            "Low",
            "Medium.",
            "High."});
            this.RiskLevel.Location = new System.Drawing.Point(155, 170);
            this.RiskLevel.Name = "RiskLevel";
            this.RiskLevel.Size = new System.Drawing.Size(185, 17);
            this.RiskLevel.TabIndex = 24;
            // 
            // Urgency
            // 
            this.Urgency.FormattingEnabled = true;
            this.Urgency.Items.AddRange(new object[] {
            "Low",
            "Medium",
            "High"});
            this.Urgency.Location = new System.Drawing.Point(155, 137);
            this.Urgency.Name = "Urgency";
            this.Urgency.Size = new System.Drawing.Size(185, 17);
            this.Urgency.TabIndex = 23;
            // 
            // Importance
            // 
            this.Importance.FormattingEnabled = true;
            this.Importance.Items.AddRange(new object[] {
            "1.",
            "2.",
            "3.",
            "4.",
            "5.",
            "6.",
            "7.",
            "8.",
            "9.",
            "10."});
            this.Importance.Location = new System.Drawing.Point(155, 105);
            this.Importance.Name = "Importance";
            this.Importance.Size = new System.Drawing.Size(185, 17);
            this.Importance.TabIndex = 22;
            this.Importance.SelectedIndexChanged += new System.EventHandler(this.lstImportance_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(27, 170);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(80, 16);
            this.label5.TabIndex = 21;
            this.label5.Text = "Risk Level";
            // 
            // txtEstCost
            // 
            this.txtEstCost.Location = new System.Drawing.Point(155, 68);
            this.txtEstCost.Name = "txtEstCost";
            this.txtEstCost.Size = new System.Drawing.Size(185, 20);
            this.txtEstCost.TabIndex = 20;
            // 
            // txtBudget
            // 
            this.txtBudget.Location = new System.Drawing.Point(155, 35);
            this.txtBudget.Name = "txtBudget";
            this.txtBudget.Size = new System.Drawing.Size(185, 20);
            this.txtBudget.TabIndex = 19;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(27, 137);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 16);
            this.label4.TabIndex = 18;
            this.label4.Text = "Urgency Level";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(27, 105);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(126, 16);
            this.label3.TabIndex = 17;
            this.label3.Text = "Importance Level";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(27, 71);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(111, 16);
            this.label2.TabIndex = 16;
            this.label2.Text = "Estimated Cost";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(27, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 16);
            this.label1.TabIndex = 15;
            this.label1.Text = "Budget";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(854, 450);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnEvaluate);
            this.Controls.Add(this.txtOutput);
            this.Controls.Add(this.RiskLevel);
            this.Controls.Add(this.Urgency);
            this.Controls.Add(this.Importance);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtEstCost);
            this.Controls.Add(this.txtBudget);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnEvaluate;
        private System.Windows.Forms.RichTextBox txtOutput;
        private System.Windows.Forms.ListBox RiskLevel;
        private System.Windows.Forms.ListBox Urgency;
        private System.Windows.Forms.ListBox Importance;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtEstCost;
        private System.Windows.Forms.TextBox txtBudget;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}

