using System.ComponentModel;
using System.Diagnostics.Eventing.Reader;
using System.Windows.Forms;

namespace Teacher_Assignment_4._2
{
    public partial class loginPage : Form
    {
        public loginPage()
        {
            InitializeComponent();

        }

        private void attemptLogin_Click(object sender, EventArgs e)
        {
            //if username exist and password matches move to form 2

            if (userNameTxt.Text == "Teacher" && passwordTxt.Text == "Admin")
            {
                this.Hide();
                Form2 form2 = new Form2();
                form2.ShowDialog();
            }
            else
            {
                MessageBox.Show("Invaild username or password");
            }
        }

        



        // starting a teacher login then another open another window


    }
}
