using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UserCheck
{
    public partial class Form2 : Form
    {
        internal static string activeuser;

        public Form2()
        {
            InitializeComponent();
        }
        String admin = "admin";
        String adminpass = "admin123";

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form1= Application.OpenForms.OfType<Form1>().FirstOrDefault();
            if (form1 != null)
            {
                form1.Show();
            }
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool isUsernameCorrect = false;
            bool isPasswordCorrect = false;

            if (textBox1.Text == admin && textBox2.Text == adminpass)
            {   
                textBox1.Clear();
                textBox2.Clear();


                Form4 form4 = Application.OpenForms.OfType<Form4>().FirstOrDefault();
                if (form4 == null)
                {
                    form4 = new Form4();
                    form4.Show();
                    
                }
                else
                {
                    form4.BringToFront();
                    form4.Visible = true;
                }
                this.Hide();
                return;
            }

            for (int j = 0; j < Form1.i; j++)
            {
                if (textBox1.Text == Form1.username[j]&& textBox2.Text == Form1.password[j])
                {
                    activeuser = Form1.username[j];
                    Form1.activeUserRowIndex = j;
                    isUsernameCorrect = true;
                    isPasswordCorrect = true;
                }
            }

             

            if (textBox1.Text == "" || textBox2.Text == "")
            {
                errorProvider1.SetError(textBox1, "Please enter username");
                errorProvider2.SetError(textBox2, "Please enter password");
            }
            else
            {
                errorProvider1.Clear();
                errorProvider2.Clear();

                if (isUsernameCorrect && isPasswordCorrect)
                {
                    textBox1.Clear();
                    textBox2.Clear();


                    Form4 form4 = Application.OpenForms.OfType<Form4>().FirstOrDefault();
                    if (form4 == null)
                    {
                        form4 = new Form4();
                        form4.Show();
                        form4.Visible = false;
                    }

                    
                    Form3 form3 = new Form3(form4);
                    //form3.KitabOxundu += KitabForm3denGeldi;
                    form3.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        //private void KitabForm3denGeldi(string kitabAdi, string muellif, string veziyyet)
        //{
        //    //Form1 form1 = Application.OpenForms.OfType<Form1>().FirstOrDefault();
        //    //if (form1 == null) return;
        //    //int rowIndex = Form1.activeUserRowIndex;
        //    //if (rowIndex < 0) return;
        //    //var row = form1.dataGridView1.Rows[rowIndex];
        //    //row.Cells["Column4"].Value = kitabAdi;
        //    //row.Cells["Column5"].Value = muellif;
        //    //row.Cells["Column6"].Value = veziyyet;

        //    //form1.dataGridView1.Refresh();

        //    Form1.UserBook userBook = new Form1.UserBook();




        //}


    }

}
