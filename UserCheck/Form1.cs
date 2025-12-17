namespace UserCheck
{
    public partial class Form1 : Form
    {
        public static List<UserBook> UserBooks = new List<UserBook>();
        public Form1()
        {
            InitializeComponent();
        }
        public static string[] username=new string[120];
        public static string[] password = new string[120];
        public static string[] date= new string[120];
        public static int i = 0;
        public static int activeUserRowIndex = -1;
        
        private void button1_Click(object sender, EventArgs e)
        {

            

            if (textBox1.Text == "" || textBox2.Text == "")
            {
             
                errorProvider1.SetError(textBox1, "Please enter username");
                errorProvider2.SetError(textBox2, "Please enter password");
            }
            else
            {
                notifyIcon1.BalloonTipTitle = "Information";
                notifyIcon1.BalloonTipText = "User Added Successfully";
                notifyIcon1.BalloonTipIcon = ToolTipIcon.Info;
                notifyIcon1.ShowBalloonTip(10000);

                errorProvider1.Clear();
                errorProvider2.Clear();
              
                String user_name = textBox1.Text;
                String pass_word = textBox2.Text;
                String date_now = DateTime.Now.ToString();

                username[i]=user_name;
                password[i] = pass_word;
                date[i] = date_now;
                i++;
                
                dataGridView1.Rows.Add(user_name, pass_word, date_now);
                
                textBox1.Clear();
                textBox2.Clear();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.Show();
            this.Hide();
        }
        public class UserBook
        {
            public string username { get; set; }
            public string bookName { get; set; }
            public string muellif { get; set; }
            public string veziyyet { get; set; }
        }
        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {

        }
    }
}
