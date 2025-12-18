namespace Auto_Clicker
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            TimerLabel = new Label();
            TimerTextBox = new TextBox();
            KeyLabel = new Label();
            labelDescription = new Label();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // TimerLabel
            // 
            TimerLabel.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TimerLabel.Location = new Point(10, 50);
            TimerLabel.Name = "TimerLabel";
            TimerLabel.Size = new Size(72, 35);
            TimerLabel.TabIndex = 0;
            TimerLabel.Text = "Timer:";
            // 
            // TimerTextBox
            // 
            TimerTextBox.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TimerTextBox.Location = new Point(80, 50);
            TimerTextBox.Name = "TimerTextBox";
            TimerTextBox.Size = new Size(140, 26);
            TimerTextBox.TabIndex = 1;
            TimerTextBox.TextChanged += ChangeTimerValue;
            TimerTextBox.KeyPress += TimerTextBox_KeyPress;
            // 
            // KeyLabel
            // 
            KeyLabel.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            KeyLabel.Location = new Point(-1, -2);
            KeyLabel.Name = "KeyLabel";
            KeyLabel.Size = new Size(239, 50);
            KeyLabel.TabIndex = 2;
            KeyLabel.Text = "Button: F8";
            KeyLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelDescription
            // 
            labelDescription.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDescription.Location = new Point(2, 8);
            labelDescription.Name = "labelDescription";
            labelDescription.Size = new Size(207, 51);
            labelDescription.TabIndex = 3;
            labelDescription.Text = "Time between clicks in milliseconds.";
            labelDescription.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ButtonShadow;
            panel1.Controls.Add(labelDescription);
            panel1.Location = new Point(12, 82);
            panel1.Name = "panel1";
            panel1.Size = new Size(210, 67);
            panel1.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(234, 155);
            Controls.Add(panel1);
            Controls.Add(KeyLabel);
            Controls.Add(TimerTextBox);
            Controls.Add(TimerLabel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Auto Clicker";
            Load += Form_Load;
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label TimerLabel;
        private TextBox TimerTextBox;
        private Label KeyLabel;
        private Label labelDescription;
        private Panel panel1;
    }
}
