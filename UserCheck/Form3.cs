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
    public partial class Form3 : Form
    {
        internal static string sifarisID;
        internal static string musteriID;
        internal static string musteriName;
        internal static string miqdar;
        public event Action <string, string, string> KitabOxundu;
        private Form4 form4;
        public Form3(Form4 form4)
        {
            InitializeComponent();
            this.form4 = form4;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            label1.Text = "Welcome " + Form2.activeuser + "!";

            var userBooks = Form1.UserBooks.Where(b => b.username == Form2.activeuser);
            foreach (var book in userBooks)
            {
                dataGridView1.Rows.Add(book.bookName, book.muellif, book.veziyyet);
            }

            //Form1 form1 = Application.OpenForms.OfType<Form1>().FirstOrDefault();
            //if (form1 == null) return;

            //int rowIndex = Form1.activeUserRowIndex;
            //if (rowIndex < 0) return;

            //var userRow = form1.dataGridView1.Rows[rowIndex];

           
            //if (userRow.Cells["Column4"].Value != null)
            //{
            //    string kitabAdi = userRow.Cells["Column4"].Value.ToString();
            //    string muellif = userRow.Cells["Column5"].Value.ToString();
            //    string veziyyet = userRow.Cells["Column6"].Value.ToString();

            
            //    dataGridView1.Rows.Add(kitabAdi, muellif, veziyyet);


        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (form4 == null || form4.IsDisposed)
            {
                form4.Close();
            }
            Form2 form2 = Application.OpenForms.OfType<Form2>().FirstOrDefault();
            if (form2 != null)
            {
                form2.Show();
            }
            this.Close();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string axtarilan = textBox1.Text.Trim();
            bool tapildi = false;

            foreach (DataGridViewRow row in form4.dataGridView1.Rows)
            {
                if (row.Cells[0].Value != null &&
                    row.Cells[0].Value.ToString().Equals(axtarilan, StringComparison.OrdinalIgnoreCase))
                {
                    
                    
                        string kitabAdi = row.Cells[0].Value.ToString();
                        string muellif = row.Cells[1].Value.ToString();
                        string veziyyet = row.Cells[2].Value.ToString();

                        dataGridView1.Rows.Add(kitabAdi, muellif, veziyyet);

                        tapildi = true;
                        break;       
                }
            }

            if (tapildi)
            {
               MessageBox.Show("Kitab tapıldı və əlavə olundu!");
            }
                
            else
                MessageBox.Show("Kitab tapılmadı!");

            textBox1.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Zəhmət olmasa, kitab seçin.");
                return;
            }
            string kitabAdi = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            string muellif = dataGridView1.CurrentRow.Cells[1].Value.ToString();

            var form4Row = form4.dataGridView1.Rows
                .Cast<DataGridViewRow>()
                .FirstOrDefault(r => r.Cells[0].Value != null && r.Cells[0].Value.ToString() == kitabAdi);
            if (form4Row != null && form4Row.Cells["Column3"].Value.ToString() == "Oxunur")
            {
                MessageBox.Show("Bu kitab artıq oxunur!");
                return;
            }



            //KitabOxundu?.Invoke(kitabAdi, muellif, veziyyet);
            Form1.UserBooks.Add(new Form1.UserBook()
            {
                username = Form2.activeuser,
                bookName = kitabAdi,
                muellif = muellif,
                veziyyet = "Oxunur"
            });

            // Form4-də kitab vəziyyətini dəyiş
            if (form4Row != null)
            {
                form4Row.Cells["Column3"].Value = "Oxunur";
            }
                

            MessageBox.Show("Kitab oxundu olaraq işarələndi!");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Zəhmət olmasa, qaytarmaq istədiyiniz kitabı seçin.");
                return;
            }

            string kitabAdi = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            var bookToRemove = Form1.UserBooks.FirstOrDefault(b => b.username == Form2.activeuser && b.bookName == kitabAdi);
            if (bookToRemove != null)
            {
                Form1.UserBooks.Remove(bookToRemove);
            }
            var form4Row = form4.dataGridView1.Rows
                             .Cast<DataGridViewRow>()
                             .FirstOrDefault(r => r.Cells[0].Value.ToString() == kitabAdi);
            if (form4Row != null)
            {
                form4Row.Cells["Column3"].Value = "Oxunmur";
            }
            dataGridView1.Rows.Remove(dataGridView1.CurrentRow);

            MessageBox.Show("Kitab qaytarıldı!");
        }
    }
}
