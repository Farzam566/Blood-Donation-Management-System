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
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
            golugolu(button1);
            golugolu(button2);
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.FlatAppearance.BorderSize = 0;
            panel1.Paint += (s, e) => {
                ControlPaint.DrawBorder(e.Graphics, panel1.ClientRectangle,
                    Color.Black, 5, ButtonBorderStyle.Solid,
                    Color.Black, 5, ButtonBorderStyle.Solid,
                    Color.Black, 5, ButtonBorderStyle.Solid,
                    Color.Black, 5, ButtonBorderStyle.Solid);
            };
            comboBox1.SelectedIndex = 0;
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            LoadB();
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
        private void LoadB()
        {
            SqlConnection cn = new SqlConnection("Data Source=DESKTOP-0IE4UM6;Initial Catalog=BloodDonationProject;Integrated Security=True;Encrypt=False");
            cn.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT BloodID, DonorID, BloodGroup, Units, ExpiryDate, Status FROM BloodInventory WHERE Status = 'Available' ORDER BY ExpiryDate ASC", cn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            cn.Close();
        }
        private void Form6_Load(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string sbg = comboBox1.SelectedItem.ToString();
            SqlConnection cn = new SqlConnection("Data Source=DESKTOP-0IE4UM6;Initial Catalog=BloodDonationProject;Integrated Security=True;Encrypt=False");
            cn.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT BloodID, DonorID, BloodGroup, Units, ExpiryDate, Status FROM BloodInventory WHERE BloodGroup = @BloodGroup AND Status = 'Available' ORDER BY ExpiryDate ASC", cn);
            da.SelectCommand.Parameters.AddWithValue("@BloodGroup", sbg);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            cn.Close();
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show($"NO AVAILABLE {sbg} BLOOD!", "INFO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadB();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection cn = new SqlConnection("Data Source=DESKTOP-0IE4UM6;Initial Catalog=BloodDonationProject;Integrated Security=True;Encrypt=False");
            cn.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM BloodInventory WHERE ExpiryDate < GETDATE()", cn);
            int deletedCount = cmd.ExecuteNonQuery();
            cn.Close();

            MessageBox.Show($"{deletedCount} EXPIRED UNIT(s) DELETED SUCCESSFULLY!", "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadB();
        }
    }
}
