using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Teacher_Assignment_4._2
{
    //create a list of students and display on gridview
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            var lEmp = CreateStudentList();
            dataGridView1.DataSource = lEmp;
        }
        public BindingList<Student> lEmp = new BindingList<Student>();

        BindingList<Student> CreateStudentList()
        {



            lEmp.Add(new Student("1234", "ROLI", 4.5, "a"));

            lEmp.Add(new Student("1234", "ROLI", 3.9, "a"));
            lEmp.Add(new Student("1234", "ROLI", 2.8, "a"));

            lEmp.Add(new Student("1234", "ROLI", 3.3, "a"));

            lEmp.Add(new Student("1234", "ROLI", 3.5, "a"));

            lEmp.Add(new Student("1234", "ROLI", 3.6, "a"));
            lEmp.Add(new Student("1234", "ROLI", 2.5, "a"));
            lEmp.Add(new Student("1234", "ROLI", 3.2, "a"));
            lEmp.Add(new Student("1234", "ROLI", 3.7, "a"));
            lEmp.Add(new Student("1234", "ROLI", 4.0, "a"));
            return lEmp;
        }

        private void addStudentBtn_Click(object sender, EventArgs e)
        {
            string studentId = studentIdTxt.Text;
            string firstName = studentNameTxt.Text;
            double gpa = Convert.ToDouble(gpaTxt.Text);
            string grade = gradeTxt.Text;

            Student orecord = new Student(studentId, firstName, gpa, grade);
            lEmp.Add(orecord);
        }

        private void deleteStudentBtn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0 && dataGridView1.SelectedRows[0].Index >= 0)
            {
                lEmp.RemoveAt(dataGridView1.SelectedRows[0].Index);

            }
            else
            {
                MessageBox.Show("Please select a Student to delete.");
            }

        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {


           




        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            // Find the student with the highest GPA
            if (lEmp.Count == 0)
            {
                MessageBox.Show("No students available.");
                return;
            }

            Student highestGpaStudent = lEmp[0];// start with first student assuming they have highest gpa
            for (int studentIndex = 1; studentIndex < lEmp.Count; studentIndex++) 
                // loop through each student starting at the second student based on number of students in list 
            {
                Student student = lEmp[studentIndex];//student is equal to the student we are wanting to compare to our current highest student.
                if (student.Gpa > highestGpaStudent.Gpa)
                {
                    highestGpaStudent = student;
                }
            }

            MessageBox.Show($"{highestGpaStudent.FirstName} has the Highest Gpa: {highestGpaStudent.Gpa}");
        }
            
        }
    }

