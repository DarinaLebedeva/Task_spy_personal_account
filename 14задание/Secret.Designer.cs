namespace _14задание
{
    partial class Secret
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Secret));
            this.label1 = new System.Windows.Forms.Label();
            this.gotItButton = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.SandyBrown;
            this.label1.Location = new System.Drawing.Point(166, 131);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(572, 225);
            this.label1.TabIndex = 0;
            this.label1.Text = resources.GetString("label1.Text");
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // gotItButton
            // 
            this.gotItButton.AutoSize = true;
            this.gotItButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.gotItButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.gotItButton.Location = new System.Drawing.Point(680, 370);
            this.gotItButton.Name = "gotItButton";
            this.gotItButton.Size = new System.Drawing.Size(62, 25);
            this.gotItButton.TabIndex = 1;
            this.gotItButton.Text = "Got it.";
            this.gotItButton.Click += new System.EventHandler(this.gotItButton_Click);
            // 
            // Secret
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(934, 530);
            this.Controls.Add(this.gotItButton);
            this.Controls.Add(this.label1);
            this.Name = "Secret";
            this.Text = "Secret";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label gotItButton;
    }
}