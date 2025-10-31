namespace UP_Koshelev_27v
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
            label1 = new Label();
            txtHeight = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            listBoxStudents = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(40, 19);
            label1.TabIndex = 0;
            label1.Text = "Рост:";
            // 
            // txtHeight
            // 
            txtHeight.Location = new Point(58, 6);
            txtHeight.Name = "txtHeight";
            txtHeight.Size = new Size(534, 26);
            txtHeight.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(413, 38);
            button1.Name = "button1";
            button1.Size = new Size(86, 26);
            button1.TabIndex = 2;
            button1.Text = "Добавить";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(505, 38);
            button2.Name = "button2";
            button2.Size = new Size(86, 26);
            button2.TabIndex = 3;
            button2.Text = "Исключить";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(12, 447);
            button3.Name = "button3";
            button3.Size = new Size(580, 26);
            button3.TabIndex = 4;
            button3.Text = "Анализ";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // listBoxStudents
            // 
            listBoxStudents.FormattingEnabled = true;
            listBoxStudents.Location = new Point(12, 75);
            listBoxStudents.Name = "listBoxStudents";
            listBoxStudents.Size = new Size(580, 365);
            listBoxStudents.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(608, 479);
            Controls.Add(listBoxStudents);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txtHeight);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Анализ роста учеников";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtHeight;
        private Button button1;
        private Button button2;
        private Button button3;
        private ListBox listBoxStudents;
    }
}
