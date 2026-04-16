namespace Jesse_StudentRegistration
{
    partial class Student_Information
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
            pictureBox1 = new PictureBox();
            lblName = new Label();
            label2 = new Label();
            label4 = new Label();
            Age = new Label();
            label6 = new Label();
            Gender = new Label();
            label8 = new Label();
            label9 = new Label();
            Course = new Label();
            Year = new Label();
            label12 = new Label();
            Address = new Label();
            label14 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.GradientActiveCaption;
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(301, 34);
            label1.TabIndex = 0;
            label1.Text = "STUDENT INFORMATION";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(12, 46);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(79, 67);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // Name
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 10F);
            lblName.Location = new Point(155, 46);
            lblName.Name = "Name";
            lblName.Size = new Size(57, 19);
            lblName.TabIndex = 3;
            lblName.Text = "Sol, Lyle";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(97, 46);
            label2.Name = "label2";
            label2.Size = new Size(52, 19);
            label2.TabIndex = 4;
            label2.Text = "Name :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(97, 71);
            label4.Name = "label4";
            label4.Size = new Size(40, 19);
            label4.TabIndex = 5;
            label4.Text = "Age :";
            // 
            // Age
            // 
            Age.AutoSize = true;
            Age.Font = new Font("Segoe UI", 10F);
            Age.Location = new Point(143, 71);
            Age.Name = "Age";
            Age.Size = new Size(25, 19);
            Age.TabIndex = 6;
            Age.Text = "19";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F);
            label6.Location = new Point(97, 94);
            label6.Name = "label6";
            label6.Size = new Size(61, 19);
            label6.TabIndex = 7;
            label6.Text = "Gender :";
            // 
            // Gender
            // 
            Gender.AutoSize = true;
            Gender.Font = new Font("Segoe UI", 10F);
            Gender.Location = new Point(161, 94);
            Gender.Name = "Gender";
            Gender.Size = new Size(39, 19);
            Gender.TabIndex = 8;
            Gender.Text = "Male";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F);
            label8.Location = new Point(254, 46);
            label8.Name = "label8";
            label8.Size = new Size(59, 19);
            label8.TabIndex = 9;
            label8.Text = "Course :";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10F);
            label9.Location = new Point(254, 71);
            label9.Name = "label9";
            label9.Size = new Size(42, 19);
            label9.TabIndex = 10;
            label9.Text = "Year :";
            // 
            // Course
            // 
            Course.AutoSize = true;
            Course.Font = new Font("Segoe UI", 10F);
            Course.Location = new Point(317, 46);
            Course.Name = "Course";
            Course.Size = new Size(35, 19);
            Course.TabIndex = 11;
            Course.Text = "BSIT";
            // 
            // Year
            // 
            Year.AutoSize = true;
            Year.Font = new Font("Segoe UI", 10F);
            Year.Location = new Point(300, 71);
            Year.Name = "Year";
            Year.Size = new Size(17, 19);
            Year.TabIndex = 12;
            Year.Text = "1";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10F);
            label12.Location = new Point(12, 128);
            label12.Name = "label12";
            label12.Size = new Size(65, 19);
            label12.TabIndex = 13;
            label12.Text = "Address :";
            // 
            // Address
            // 
            Address.AutoSize = true;
            Address.Font = new Font("Segoe UI", 10F);
            Address.Location = new Point(83, 129);
            Address.Name = "Address";
            Address.Size = new Size(184, 19);
            Address.TabIndex = 14;
            Address.Text = "Basak San Nicolas, Cebu City";
            Address.Click += label13_Click;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 10F);
            label14.Location = new Point(12, 179);
            label14.Name = "label14";
            label14.Size = new Size(32, 19);
            label14.TabIndex = 15;
            label14.Text = "Edit";
            label14.Click += label14_Click;
            // 
            // Student_Information
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.images__3_;
            ClientSize = new Size(505, 219);
            Controls.Add(label14);
            Controls.Add(Address);
            Controls.Add(label12);
            Controls.Add(Year);
            Controls.Add(Course);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(Gender);
            Controls.Add(label6);
            Controls.Add(Age);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(lblName);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Name = "Student_Information";
            Text = "Student_Information";
            Load += Student_Information_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private PictureBox pictureBox1;
        private Label lblName;
        private Label label2;
        private Label label4;
        private Label Age;
        private Label label6;
        private Label Gender;
        private Label label8;
        private Label label9;
        private Label Course;
        private Label Year;
        private Label label12;
        private Label Address;
        private Label label14;
    }
}