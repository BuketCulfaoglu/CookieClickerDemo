namespace CookieClickerFormApp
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
            btnCookie = new Button();
            lblCookieCount = new Label();
            label2 = new Label();
            btnBuyAutoClicker = new Button();
            btnReset = new Button();
            panel1 = new Panel();
            lblAutoClickers = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnCookie
            // 
            btnCookie.Image = (Image)resources.GetObject("btnCookie.Image");
            btnCookie.Location = new Point(42, 52);
            btnCookie.Name = "btnCookie";
            btnCookie.Size = new Size(378, 340);
            btnCookie.TabIndex = 0;
            btnCookie.UseVisualStyleBackColor = true;
            btnCookie.Click += btnCookie_Click;
            // 
            // lblCookieCount
            // 
            lblCookieCount.AutoSize = true;
            lblCookieCount.Font = new Font("Segoe UI", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblCookieCount.Location = new Point(701, 124);
            lblCookieCount.Name = "lblCookieCount";
            lblCookieCount.Size = new Size(42, 50);
            lblCookieCount.TabIndex = 1;
            lblCookieCount.Text = "0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.Location = new Point(14, 26);
            label2.Name = "label2";
            label2.Size = new Size(177, 21);
            label2.TabIndex = 2;
            label2.Text = "Auto Clickers You Have :";
            // 
            // btnBuyAutoClicker
            // 
            btnBuyAutoClicker.BackColor = SystemColors.ControlDarkDark;
            btnBuyAutoClicker.FlatStyle = FlatStyle.System;
            btnBuyAutoClicker.Font = new Font("Segoe UI", 48F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnBuyAutoClicker.Location = new Point(125, 68);
            btnBuyAutoClicker.Name = "btnBuyAutoClicker";
            btnBuyAutoClicker.Size = new Size(66, 73);
            btnBuyAutoClicker.TabIndex = 3;
            btnBuyAutoClicker.Text = "↑";
            btnBuyAutoClicker.UseVisualStyleBackColor = false;
            btnBuyAutoClicker.Click += btnBuyAutoClicker_Click;
            // 
            // btnReset
            // 
            btnReset.BackColor = SystemColors.ActiveCaptionText;
            btnReset.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnReset.ForeColor = SystemColors.ButtonFace;
            btnReset.Location = new Point(663, 52);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(101, 51);
            btnReset.TabIndex = 4;
            btnReset.Text = "reset";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlDarkDark;
            panel1.Controls.Add(lblAutoClickers);
            panel1.Controls.Add(btnBuyAutoClicker);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(451, 225);
            panel1.Name = "panel1";
            panel1.Size = new Size(313, 167);
            panel1.TabIndex = 5;
            // 
            // lblAutoClickers
            // 
            lblAutoClickers.AutoSize = true;
            lblAutoClickers.Font = new Font("Segoe UI", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblAutoClickers.Location = new Point(250, 3);
            lblAutoClickers.Name = "lblAutoClickers";
            lblAutoClickers.Size = new Size(42, 50);
            lblAutoClickers.TabIndex = 4;
            lblAutoClickers.Text = "0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.Location = new Point(454, 137);
            label1.Name = "label1";
            label1.Size = new Size(224, 21);
            label1.TabIndex = 6;
            label1.Text = "Number Of Cookies You Have :";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 445);
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(btnReset);
            Controls.Add(lblCookieCount);
            Controls.Add(btnCookie);
            Name = "Form1";
            Text = "Cookie Clicker";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCookie;
        private Label lblCookieCount;
        private Label label2;
        private Button btnBuyAutoClicker;
        private Button btnReset;
        private Panel panel1;
        private Label lblAutoClickers;
        private Label label1;
    }
}
