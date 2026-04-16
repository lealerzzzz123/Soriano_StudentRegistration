using System.Text.Json;

namespace Jesse_StudentRegistration
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        const string PathFile = "Student_Database.txt";

        public static void LoadFromTextFile()
        {
            if (!File.Exists(PathFile)) return;

            string existingJson = File.ReadAllText(PathFile);
            if (string.IsNullOrWhiteSpace(existingJson)) return;

            Student_Registration.listOfStudents = JsonSerializer.Deserialize<List<Student_Class>>(existingJson)!;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadFromTextFile();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Student_List listForm = new Student_List();
            listForm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Student_Registration regForm = new Student_Registration(null!);
            regForm.ShowDialog();
        }
    }
}
