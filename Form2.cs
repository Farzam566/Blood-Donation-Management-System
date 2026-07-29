using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
namespace BloodDonationMGS
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            panel2.BackColor = Color.FromArgb(180, Color.Black);
            panel3.BackColor = Color.FromArgb(180, Color.Black);
            golugolu(button1);
            golugolu(button2);
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.FlatAppearance.BorderSize = 0;
        }
        private void golugolu(Button b)
        {
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            int radius = 20;
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(b.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(b.Width - radius, b.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, b.Height - radius, radius, radius, 90, 90);
            path.CloseAllFigures();
            b.Region = new Region(path);
        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string pass = textBox2.Text;
            string conf_pass = textBox3.Text;
            if(string.IsNullOrEmpty(username) || string.IsNullOrEmpty(pass) || string.IsNullOrEmpty(conf_pass))
            {
                MessageBox.Show("USERNAME AND PASSWORD IS REQUIRED", "ERROR!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                return;
            }
            if (textBox2.Text != textBox3.Text)
            {
                MessageBox.Show("PASSWORDS DO NOT MATCH","ERROR!",MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                return;
            }
            SqlConnection cn = new SqlConnection("Data Source=DESKTOP-0IE4UM6;Initial Catalog=BloodDonationProject;Integrated Security=True;Encrypt=False");
            cn.Open();
            SqlCommand chckuser = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Username=@Username", cn);
            chckuser.Parameters.AddWithValue("@Username", username);
            int check=(int)chckuser.ExecuteScalar();
            if (check > 0)
            {
                MessageBox.Show("USER WITH THIS USERNAME ALREADY EXIST", "ERROR!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                return;
            }
            SqlCommand cmd = new SqlCommand("INSERT INTO USERS (Username,Password) VALUES(@Username,@Password)",cn);
            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@Password", pass);
            cmd.ExecuteNonQuery();
            cn.Close();
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            MessageBox.Show("SIGNUP SUCCESSFULL", "WELCOME", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Form3 f3 = new Form3();
            f3.Show();
            this.Hide();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            string ussername = textBox4.Text.Trim();
            string passs = textBox5.Text;
            if (string.IsNullOrEmpty(ussername) || string.IsNullOrEmpty(passs))
            {
                MessageBox.Show("USERNAME AND PASSWORD IS REQUIRED", "ERROR!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                textBox4.Text = "";
                textBox5.Text = "";
                return;
            }
            SqlConnection cn = new SqlConnection("Data Source=DESKTOP-0IE4UM6;Initial Catalog=BloodDonationProject;Integrated Security=True;Encrypt=False");
            cn.Open();
            SqlCommand cmd=new SqlCommand("SELECT COUNT(*) FROM Users WHERE Username = @Username AND Password = @Password", cn);
            cmd.Parameters.AddWithValue("@Username", ussername);
            cmd.Parameters.AddWithValue("@Password", passs);
            int chc_user=(int)cmd.ExecuteScalar();
            cn.Close();
            if (chc_user > 0)
            {
                MessageBox.Show("LOGIN SUCCESSFULL","WELCOME", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Form3 f3 = new Form3();
                f3.Show();
                this.Hide();
                return;
            }
            else
            {
                MessageBox.Show("USERNAME OR PASSWORD IS INCORRECT", "ERROR!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                textBox4.Text = "";
                textBox5.Text = "";
            }
        }
    }
}
