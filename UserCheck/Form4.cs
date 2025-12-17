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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add("1984", "George Orwell", "Oxunmur");
            dataGridView1.Rows.Add("Moby Dick", "Herman Melville", "Oxunmur");
            dataGridView1.Rows.Add("Pride and Prejudice", "Jane Austen", "Oxunmur");
            dataGridView1.Rows.Add("The Great Gatsby", "F. Scott Fitzgerald", "Oxunmur");
            dataGridView1.Rows.Add("To Kill a Mockingbird", "Harper Lee", "Oxunmur");
            dataGridView1.Rows.Add("Crime and Punishment", "Fyodor Dostoyevsky", "Oxunmur");
            dataGridView1.Rows.Add("The Catcher in the Rye", "J.D. Salinger", "Oxunmur");
            dataGridView1.Rows.Add("War and Peace", "Leo Tolstoy", "Oxunmur");
            dataGridView1.Rows.Add("The Hobbit", "J.R.R. Tolkien", "Oxunmur");
            dataGridView1.Rows.Add("Brave New World", "Aldous Huxley", "Oxunmur");
            dataGridView1.Rows.Add("Anna Karenina", "Leo Tolstoy", "Oxunmur");
            dataGridView1.Rows.Add("The Odyssey", "Homer", "Oxunmur");
            dataGridView1.Rows.Add("Les Misérables", "Victor Hugo", "Oxunmur");
            dataGridView1.Rows.Add("The Divine Comedy", "Dante Alighieri", "Oxunmur");
            dataGridView1.Rows.Add("Hamlet", "William Shakespeare", "Oxunmur");
            dataGridView1.Rows.Add("The Iliad", "Homer", "Oxunmur");
            dataGridView1.Rows.Add("Frankenstein", "Mary Shelley", "Oxunmur");
            dataGridView1.Rows.Add("Dracula", "Bram Stoker", "Oxunmur");
            dataGridView1.Rows.Add("Don Quixote", "Miguel de Cervantes", "Oxunmur");
            dataGridView1.Rows.Add("The Brothers Karamazov", "Fyodor Dostoyevsky", "Oxunmur");
            dataGridView1.Rows.Add("Alice's Adventures in Wonderland", "Lewis Carroll", "Oxunmur");
            dataGridView1.Rows.Add("The Count of Monte Cristo", "Alexandre Dumas", "Oxunmur");
            dataGridView1.Rows.Add("Great Expectations", "Charles Dickens", "Oxunmur");
            dataGridView1.Rows.Add("Jane Eyre", "Charlotte Bronte", "Oxunmur");
            dataGridView1.Rows.Add("Wuthering Heights", "Emily Bronte", "Oxunmur");
            dataGridView1.Rows.Add("The Picture of Dorian Gray", "Oscar Wilde", "Oxunmur");
            dataGridView1.Rows.Add("Fahrenheit 451", "Ray Bradbury", "Oxunmur");
            dataGridView1.Rows.Add("A Tale of Two Cities", "Charles Dickens", "Oxunmur");
            dataGridView1.Rows.Add("The Lord of the Rings", "J.R.R. Tolkien", "Oxunmur");
            dataGridView1.Rows.Add("Catch-22", "Joseph Heller", "Oxunmur");

            dataGridView1.CellFormatting += DataGridView1_CellFormatting;


            

        }
        private void DataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "Column3")
            {
                if (e.Value != null)
                {
                    string status = e.Value.ToString();
                    if (status == "Oxunur")
                    {
                        e.CellStyle.BackColor = Color.LightCoral;
                        e.CellStyle.ForeColor = Color.Black;
                    }
                    else if (status == "Oxunmur")
                    {
                        e.CellStyle.BackColor = Color.LightGreen;
                        e.CellStyle.ForeColor = Color.Black;
                    }
                }
            }
        }
        public string[] KitabTap(string ad)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[0].Value != null &&
                    row.Cells[0].Value.ToString().Equals(ad, StringComparison.OrdinalIgnoreCase))
                {
                    return new string[]
                    {
                row.Cells[0].Value.ToString(),
                row.Cells[1].Value.ToString(),
                row.Cells[2].Value.ToString()
                    };
                }
            }
            return null;
        }


        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string kitabAdi = textBox1.Text.Trim();
            string muellif = textBox2.Text.Trim();
            string veziyyet = comboBox1.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(kitabAdi) || string.IsNullOrEmpty(muellif) || string.IsNullOrEmpty(veziyyet))
            {
                MessageBox.Show("Zəhmət olmasa, bütün sahələri doldurun!");
                return;
            }

            
            dataGridView1.Rows.Add(kitabAdi, muellif, veziyyet);

           
            textBox1.Clear();
            textBox2.Clear();
            comboBox1.SelectedIndex = -1;

            MessageBox.Show("Yeni kitab əlavə olundu!");
        }
    }
}
