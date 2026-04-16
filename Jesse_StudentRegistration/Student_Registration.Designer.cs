namespace Jesse_StudentRegistration
{
    partial class Student_Registration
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            FirstName = new TextBox();
            LastName = new TextBox();
            MiddleInitial = new TextBox();
            textBox6 = new TextBox();
            textBox7 = new TextBox();
            textBox8 = new TextBox();
            button1 = new Button();
            Gender = new ComboBox();
            BirthDay = new DateTimePicker();
            button2 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 23F, FontStyle.Bold);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(332, 38);
            label1.TabIndex = 0;
            label1.Text = "STUDENT REGISTRATION";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(12, 57);
            label2.Name = "label2";
            label2.Size = new Size(93, 21);
            label2.TabIndex = 1;
            label2.Text = "First Name :";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(12, 86);
            label3.Name = "label3";
            label3.Size = new Size(91, 21);
            label3.TabIndex = 2;
            label3.Text = "Last Name :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(11, 115);
            label4.Name = "label4";
            label4.Size = new Size(107, 21);
            label4.TabIndex = 3;
            label4.Text = "Middle Initial :";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(11, 143);
            label5.Name = "label5";
            label5.Size = new Size(80, 21);
            label5.TabIndex = 4;
            label5.Text = "Birthdate :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.Location = new Point(11, 171);
            label6.Name = "label6";
            label6.Size = new Size(68, 21);
            label6.TabIndex = 5;
            label6.Text = "Gender :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F);
            label7.Location = new Point(11, 199);
            label7.Name = "label7";
            label7.Size = new Size(73, 21);
            label7.TabIndex = 6;
            label7.Text = "Address :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F);
            label8.Location = new Point(11, 227);
            label8.Name = "label8";
            label8.Size = new Size(66, 21);
            label8.TabIndex = 7;
            label8.Text = "Course :";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F);
            label9.Location = new Point(11, 255);
            label9.Name = "label9";
            label9.Size = new Size(47, 21);
            label9.TabIndex = 8;
            label9.Text = "Year :";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F);
            label10.Location = new Point(11, 283);
            label10.Name = "label10";
            label10.Size = new Size(60, 21);
            label10.TabIndex = 9;
            label10.Text = "Image :";
            // 
            // FirstName
            // 
            FirstName.Location = new Point(111, 57);
            FirstName.Name = "FirstName";
            FirstName.Size = new Size(233, 23);
            FirstName.TabIndex = 10;
            // 
            // LastName
            // 
            LastName.Location = new Point(109, 85);
            LastName.Name = "LastName";
            LastName.Size = new Size(235, 23);
            LastName.TabIndex = 11;
            LastName.TextChanged += textBox2_TextChanged;
            // 
            // MiddleInitial
            // 
            MiddleInitial.Location = new Point(122, 114);
            MiddleInitial.Name = "MiddleInitial";
            MiddleInitial.Size = new Size(222, 23);
            MiddleInitial.TabIndex = 12;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(89, 200);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(255, 23);
            textBox6.TabIndex = 15;
            // 
            // textBox7
            // 
            textBox7.Location = new Point(81, 227);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(263, 23);
            textBox7.TabIndex = 16;
            // 
            // textBox8
            // 
            textBox8.Location = new Point(62, 255);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(282, 23);
            textBox8.TabIndex = 17;
            // 
            // button1
            // 
            button1.Location = new Point(77, 285);
            button1.Name = "button1";
            button1.Size = new Size(71, 21);
            button1.TabIndex = 18;
            button1.UseVisualStyleBackColor = true;
            // 
            // Gender
            // 
            Gender.DropDownStyle = ComboBoxStyle.DropDownList;
            Gender.FormattingEnabled = true;
            Gender.Items.AddRange(new object[] { "Male", "Female" });
            Gender.Location = new Point(84, 170);
            Gender.Name = "Gender";
            Gender.Size = new Size(92, 23);
            Gender.TabIndex = 19;
            // 
            // BirthDay
            // 
            BirthDay.Location = new Point(97, 141);
            BirthDay.Name = "BirthDay";
            BirthDay.Size = new Size(247, 23);
            BirthDay.TabIndex = 20;
            // 
            // button2
            // 
            button2.Location = new Point(259, 320);
            button2.Name = "button2";
            button2.Size = new Size(85, 26);
            button2.TabIndex = 21;
            button2.Text = "Save";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Student_Registration
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.images__3_;
            ClientSize = new Size(360, 450);
            Controls.Add(button2);
            Controls.Add(BirthDay);
            Controls.Add(Gender);
            Controls.Add(button1);
            Controls.Add(textBox8);
            Controls.Add(textBox7);
            Controls.Add(textBox6);
            Controls.Add(MiddleInitial);
            Controls.Add(LastName);
            Controls.Add(FirstName);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Student_Registration";
            Text = "Student_Registration";
            Load += Student_Registration_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private TextBox FirstName;
        private TextBox LastName;
        private TextBox MiddleInitial;
        private TextBox textBox6;
        private TextBox textBox7;
        private TextBox textBox8;
        private Button button1;
        private ComboBox Gender;
        private DateTimePicker BirthDay;
        private Button button2;
    }
}