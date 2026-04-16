using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Jesse_StudentRegistration
{
    public partial class Student_Information : Form
    {
        public static Student_Class? student;
        public Student_Information(string firstName)
        {
            InitializeComponent();
            student = Student_Registration.listOfStudents.FirstOrDefault(student => student.FirstName == firstName)!;
        }

        private void Student_Information_Load(object sender, EventArgs e)
        {
            int age = student.BirthDay.Year - DateTime.Now.Year;

            Age.Text = age.ToString(); ;
            Gender.Text = student.Gender;
            Address.Text = student.Address;
            Course.Text = student.Course;
            Year.Text = student.Year.ToString();
        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {
            Student_Registration editTheStudentForm = new Student_Registration(student);
            editTheStudentForm.ShowDialog();
        }
    }
}
