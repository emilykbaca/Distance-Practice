namespace Distance_Practice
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
            this.instructionLabel = new System.Windows.Forms.Label();
            this.entryTextbox = new System.Windows.Forms.TextBox();
            this.displayLabel = new System.Windows.Forms.Label();
            this.fiveButton = new System.Windows.Forms.Button();
            this.eightButton = new System.Windows.Forms.Button();
            this.tenButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // instructionLabel
            // 
            this.instructionLabel.AutoSize = true;
            this.instructionLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.instructionLabel.Location = new System.Drawing.Point(44, 45);
            this.instructionLabel.Name = "instructionLabel";
            this.instructionLabel.Size = new System.Drawing.Size(374, 29);
            this.instructionLabel.TabIndex = 0;
            this.instructionLabel.Text = "Enter the speed in miles per hour:";
            // 
            // entryTextbox
            // 
            this.entryTextbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.entryTextbox.Location = new System.Drawing.Point(424, 39);
            this.entryTextbox.Name = "entryTextbox";
            this.entryTextbox.Size = new System.Drawing.Size(240, 35);
            this.entryTextbox.TabIndex = 1;
            this.entryTextbox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // displayLabel
            // 
            this.displayLabel.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.displayLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.displayLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.displayLabel.Location = new System.Drawing.Point(44, 87);
            this.displayLabel.Name = "displayLabel";
            this.displayLabel.Size = new System.Drawing.Size(592, 31);
            this.displayLabel.TabIndex = 2;
            this.displayLabel.Text = "Distance:";
            // 
            // fiveButton
            // 
            this.fiveButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.fiveButton.Location = new System.Drawing.Point(93, 130);
            this.fiveButton.Name = "fiveButton";
            this.fiveButton.Size = new System.Drawing.Size(119, 44);
            this.fiveButton.TabIndex = 3;
            this.fiveButton.Text = "5 Hours";
            this.fiveButton.UseVisualStyleBackColor = true;
            this.fiveButton.Click += new System.EventHandler(this.fiveButton_Click);
            // 
            // eightButton
            // 
            this.eightButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.eightButton.Location = new System.Drawing.Point(278, 130);
            this.eightButton.Name = "eightButton";
            this.eightButton.Size = new System.Drawing.Size(113, 44);
            this.eightButton.TabIndex = 4;
            this.eightButton.Text = "8 Hours";
            this.eightButton.UseVisualStyleBackColor = true;
            this.eightButton.Click += new System.EventHandler(this.eightButton_Click);
            // 
            // tenButton
            // 
            this.tenButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.tenButton.Location = new System.Drawing.Point(477, 130);
            this.tenButton.Name = "tenButton";
            this.tenButton.Size = new System.Drawing.Size(108, 44);
            this.tenButton.TabIndex = 5;
            this.tenButton.Text = "10 Hours";
            this.tenButton.UseVisualStyleBackColor = true;
            this.tenButton.Click += new System.EventHandler(this.tenButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(679, 186);
            this.Controls.Add(this.tenButton);
            this.Controls.Add(this.eightButton);
            this.Controls.Add(this.fiveButton);
            this.Controls.Add(this.displayLabel);
            this.Controls.Add(this.entryTextbox);
            this.Controls.Add(this.instructionLabel);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label instructionLabel;
        private System.Windows.Forms.TextBox entryTextbox;
        private System.Windows.Forms.Label displayLabel;
        private System.Windows.Forms.Button fiveButton;
        private System.Windows.Forms.Button eightButton;
        private System.Windows.Forms.Button tenButton;
    }
}

