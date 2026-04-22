namespace Simple_Lottery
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
            label1 = new Label();
            txtLuckyNumber = new TextBox();
            btnPlay = new Button();
            lblResult = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(413, 60);
            label1.Name = "label1";
            label1.Size = new Size(212, 20);
            label1.TabIndex = 0;
            label1.Text = "Enter your lucky number (1-20)";
            // 
            // txtLuckyNumber
            // 
            txtLuckyNumber.Location = new Point(458, 123);
            txtLuckyNumber.Name = "txtLuckyNumber";
            txtLuckyNumber.Size = new Size(125, 27);
            txtLuckyNumber.TabIndex = 1;
            // 
            // btnPlay
            // 
            btnPlay.BackColor = Color.Lime;
            btnPlay.ForeColor = Color.Black;
            btnPlay.Location = new Point(217, 143);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(94, 54);
            btnPlay.TabIndex = 2;
            btnPlay.Text = "Play";
            btnPlay.UseVisualStyleBackColor = false;
            btnPlay.Click += btnPlay_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(458, 234);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(49, 20);
            lblResult.TabIndex = 3;
            lblResult.Text = "Result";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(lblResult);
            Controls.Add(btnPlay);
            Controls.Add(txtLuckyNumber);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Random Lottery";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtLuckyNumber;
        private Button btnPlay;
        private Label lblResult;
    }
}
