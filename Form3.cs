using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BloodDonationMGS
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            panel1.Paint += (s, e) => {
                ControlPaint.DrawBorder(e.Graphics, panel1.ClientRectangle,
                    Color.Red, 3, ButtonBorderStyle.Solid,  
                    Color.Red, 3, ButtonBorderStyle.Solid, 
                    Color.Red, 3, ButtonBorderStyle.Solid,  
                    Color.Red, 3, ButtonBorderStyle.Solid); 
            };
          
            golugolu(button1);
            golugolu(button2);
            golugolu(button3);
            golugolu(button4);
            golugolu(button5);
            golugolu(button6);
            LoadDashboardCounts();

            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.FlatAppearance.BorderSize = 0;
            button6.FlatStyle = FlatStyle.Flat;
            button6.FlatAppearance.BorderSize = 0;
            golugolu2(panel3,30);
            golugolu2(panel4,30);
            golugolu2(panel5, 30);
            golugolu2(panel6, 30);
            golugolu2(panel7, 30);




        }

        private void Form3_Load(object sender, EventArgs e)
        {
            label1.Text = DateTime.Now.ToString("hh:mm:ss tt");
            label2.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }
        private void LoadDashboardCounts()
        {
            SqlConnection cn = new SqlConnection("Data Source=DESKTOP-0IE4UM6;Initial Catalog=BloodDonationProject;Integrated Security=True;Encrypt=False");
            cn.Open();

            SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM Donors WHERE Deljgr = 1", cn);
            label8.Text = cmd1.ExecuteScalar().ToString();

            SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM Donations", cn);
            label9.Text = cmd2.ExecuteScalar().ToString();

            SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM HospitalRequests WHERE Status = 'Pending'", cn);
            label10.Text = cmd3.ExecuteScalar().ToString();

            SqlCommand cmd4 = new SqlCommand("SELECT ISNULL(SUM(Units), 0) FROM BloodInventory WHERE Status = 'Available' AND ExpiryDate > GETDATE()", cn);
            label11.Text = cmd4.ExecuteScalar().ToString();

            SqlCommand cmd5 = new SqlCommand("SELECT COUNT(*) FROM Drives WHERE DriveDate >= GETDATE()", cn);
            label12.Text = cmd5.ExecuteScalar().ToString();

            cn.Close();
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
        private void golugolu2(Panel p,int r)
        {
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            Rectangle rect = p.ClientRectangle;
            path.AddArc(rect.X, rect.Y, r, r, 180, 90);
            path.AddArc(rect.X + rect.Width - r, rect.Y, r, r, 270, 90);
            path.AddArc(rect.X + rect.Width - r, rect.Y + rect.Height - r,r,r, 0, 90);
            path.AddArc(rect.X, rect.Y + rect.Height - r,r,r, 90, 90);
            p.Region = new Region(path);
           
        }


        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
            Form2 f2 = new Form2();
            f2.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label1.Text = DateTime.Now.ToString("hh:mm:ss tt");
            label2.Text = DateTime.Now.ToString("dd/MM/yyyy");

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form4 f4 = new Form4();
            f4.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form5 f5 = new Form5();
            f5.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form6 f6 = new Form6();
            f6.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form7 f7= new Form7();
            f7.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form8 f8 = new Form8();
            f8.Show();
        }

        private void label12_Click(object sender, EventArgs e)
        {
           
        }
    }
}
