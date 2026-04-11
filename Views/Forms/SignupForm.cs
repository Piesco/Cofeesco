using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Madd.Models;
using Madd.Repo;
using Madd.Repos;
using Madd.Utility;

namespace Madd.Views.Forms
{
    public partial class SignupForm : Form
    {
        public SignupForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form1 = new Form1();
            form1.Show();
        }

        private async Task button2_ClickAsync(object sender, EventArgs e)
        {
           
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void SignupForm_Load(object sender, EventArgs e)
        {

        }

        private async void button2_Click(object sender, EventArgs e)
        {
            try
            {
                var validation = new Validation();
                validation.isValidTexts(textUsername.Text, textPassword.Text);
                validation.isMatchText(textPassword.Text, textConfirmPassword.Text);

                var memberRepo = new MemberRepo();
                var member = new Member
                {
                    FullName = textName.Text,
                    Email = textEmail.Text,
                    Password = textPassword.Text,
                    Phone = textPhone.Text,
                    Username = textUsername.Text,
                    IsDeleted = "0",
                    LastUpdate = DateTime.Now,
                    Code = "MBR-" + Guid.NewGuid().ToString("N").Substring(0, 8) // baris yang ditambahkan
                };

                //ketik dari baris 50 sampai 66
                var id = await memberRepo.CreateAsync(member);
                if (id > 0)
                {
                    MessageBox.Show("Sign up successful.");
                    this.Hide();
                    var form1 = new Form1();
                    form1.Show();
                }
                else
                {
                    MessageBox.Show("Sign up failed.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
