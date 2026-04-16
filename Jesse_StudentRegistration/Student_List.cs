using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Jesse_StudentRegistration
{
    public partial class Student_List : Form
    {
        public Student_List()
        {
            InitializeComponent();
        }

        private void Student_List_Load(object sender, EventArgs e)
        {
            dataGridView1.Columns.Add("FirstName", "First Name");
            dataGridView1.Columns.Add("LastName", "Last Name");
            dataGridView1.Columns.Add("Course", "Course");

            foreach (var students in Student_Registration.listOfStudents)
            {
                dataGridView1.Rows.Add(students.FirstName!, students.LastName!, students.Course!);
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string firstName = (string)dataGridView1.Rows[e.RowIndex].Cells["FirstName"].Value!;

                Student_Information infoForm = new Student_Information(firstName);

                infoForm.ShowDialog();
            }
        }
    }
}