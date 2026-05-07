namespace Hooks2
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
            txtInput = new TextBox();
            btnStartStop = new Button();
            btnRun = new Button();
            SuspendLayout();
            // 
            // txtInput
            // 
            txtInput.Location = new Point(43, 77);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(522, 23);
            txtInput.TabIndex = 0;
            // 
            // btnStartStop
            // 
            btnStartStop.Location = new Point(43, 143);
            btnStartStop.Name = "btnStartStop";
            btnStartStop.Size = new Size(522, 76);
            btnStartStop.TabIndex = 1;
            btnStartStop.Text = "Старт/Стоп";
            btnStartStop.UseVisualStyleBackColor = true;
            btnStartStop.Click += btnStartStop_Click;
            // 
            // btnRun
            // 
            btnRun.Location = new Point(43, 257);
            btnRun.Name = "btnRun";
            btnRun.Size = new Size(522, 76);
            btnRun.TabIndex = 2;
            btnRun.Text = "НАЖМИ НА МЕНЯ!";
            btnRun.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(604, 450);
            Controls.Add(btnRun);
            Controls.Add(btnStartStop);
            Controls.Add(txtInput);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtInput;
        private Button btnStartStop;
        private Button btnRun;
    }
}
