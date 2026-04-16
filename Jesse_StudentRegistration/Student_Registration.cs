using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace Jesse_StudentRegistration
{
    public partial class Student_Registration : Form
    {
        public static List<Student_Class> listOfStudents = new List<Student_Class>();
        public static Student_Class? student;

        public Student_Registration(Student_Class student)
        {
            InitializeComponent();
            student = student;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Student_Registration_Load(object sender, EventArgs e)
        {
            if (student != null)
            {
                FirstName.Text = student!.FirstName;
                LastName.Text = student.LastName;
                MiddleInitial.Text = student.MiddleInitial!.ToString();
                BirthDay.Value = student.BirthDay;
                Gender.Text = student.Gender;
                textBox6.Text = student.Address;
                textBox7.Text = student.Course;
                textBox8.Text = student.Year.ToString();
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        const string PathFile = "Student_Database.txt";

        public static void SaveToTextFile()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };

            string jsonString = JsonSerializer.Serialize(listOfStudents, options);

            File.WriteAllText(PathFile, jsonString);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (student == null)
                {
                    Student_Class student = new Student_Class
                    {
                        FirstName = FirstName.Text,
                        LastName = LastName.Text,
                        MiddleInitial = MiddleInitial.Text.ToCharArray(),
                        BirthDay = BirthDay.Value,
                        Gender = Gender.Text,
                        Address = textBox6.Text,
                        Course = textBox7.Text,
                        Year = int.Parse(textBox8.Text)
                    };
                    
                    listOfStudents.Add(student);
                    
                    SaveToTextFile();
                }
                else
                {
                    student.FirstName = FirstName.Text;
                    student.LastName = LastName.Text;
                    student.MiddleInitial = MiddleInitial.Text.ToCharArray();
                    student.BirthDay = BirthDay.Value;
                    student.Gender = Gender.Text;
                    student.Address = textBox6.Text;
                    student.Course = textBox7.Text;
                    student.Year = int.Parse(textBox8.Text);
                }

                SaveToTextFile();

                MessageBox.Show("Succesfully saved!");
            }
            catch
            {
                MessageBox.Show("All fields must not be empty");
            }
        }
    }
}
