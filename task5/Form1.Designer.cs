namespace task5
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
            orig = new ListBox();
            res = new ListBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // orig
            // 
            orig.FormattingEnabled = true;
            orig.Location = new Point(79, 62);
            orig.Name = "orig";
            orig.Size = new Size(150, 104);
            orig.TabIndex = 0;
            orig.SelectedIndexChanged += orig_SelectedIndexChanged;
            // 
            // res
            // 
            res.FormattingEnabled = true;
            res.Location = new Point(269, 62);
            res.Name = "res";
            res.Size = new Size(150, 104);
            res.TabIndex = 1;
            res.SelectedIndexChanged += res_SelectedIndexChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.HotPink;
            button1.Location = new Point(176, 183);
            button1.Name = "button1";
            button1.Size = new Size(145, 29);
            button1.TabIndex = 2;
            button1.Text = "Сдвинуть вправо";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Pink;
            ClientSize = new Size(506, 245);
            Controls.Add(button1);
            Controls.Add(res);
            Controls.Add(orig);
            Name = "Form1";
            Text = "Сдвиг массива вправо";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private ListBox orig;
        private ListBox res;
        private Button button1;
    }
}
