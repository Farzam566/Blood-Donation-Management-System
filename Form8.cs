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
    public partial class Form8 : Form
    {
        public Form8()
        {
            InitializeComponent();
            panel1.Paint += (s, e) => {
                ControlPaint.DrawBorder(e.Graphics, panel1.ClientRectangle,
                    Color.Black, 5, ButtonBorderStyle.Solid,
                    Color.Black, 5, ButtonBorderStyle.Solid,
                    Color.Black, 5, ButtonBorderStyle.Solid,
                    Color.Black, 5, ButtonBorderStyle.Solid);
            };
            LoadD();
            golugolu(button1);
            golugolu(button2);
            golugolu(button3);
            golugolu(button4);
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.FlatAppearance.BorderSize = 0;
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
        private void LoadD()
        {
            SqlConnection cn = new SqlConnection("Data Source=DESKTOP-0IE4UM6;Initial Catalog=BloodDonationProject;Integrated Security=True;Encrypt=False");
            cn.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT DriveID, DriveName, Location, DriveDate, Status FROM Drives ORDER BY DriveDate ASC", cn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            cn.Close();
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }
        private void Form8_Load(object sender, EventArgs e){}
        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox4.Text))
            {
                MessageBox.Show("FILL ALL REQUIRED FIELDS", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string status = "";
            if (radioButton1.Checked)
            {
                status = "Upcoming";
            }
            else if (radioButton2.Checked)
            {
                status = "Ongoing";
            }
            else if (radioButton3.Checked)
            {
                status = "Completed";
            }
            else
            {
                MessageBox.Show("SELECT STATUS", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            SqlConnection cn = new SqlConnection("Data Source=DESKTOP-0IE4UM6;Initial Catalog=BloodDonationProject;Integrated Security=True;Encrypt=False");
            cn.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO Drives (DriveName, Location, DriveDate, Status) VALUES (@Name, @Location, @Date, @Status)", cn);
            cmd.Parameters.AddWithValue("@Name", textBox1.Text);
            cmd.Parameters.AddWithValue("@Location", textBox4.Text);
            cmd.Parameters.AddWithValue("@Date", dateTimePicker1.Value);
            cmd.Parameters.AddWithValue("@Status", status);
            cmd.ExecuteNonQuery();
            cn.Close();
            MessageBox.Show("DRIVE ADDED SUCCESSFULLY!", "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadD();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("PLEASE SELECT A DRIVE TO UPDATE!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox4.Text))
            {
                MessageBox.Show("FILL ALL REQUIRED FIELDS", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int driveID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["DriveID"].Value);
            string status = "";
            if (radioButton1.Checked)
            {
                status = "Upcoming";
            }
            else if (radioButton2.Checked)
            {
                status = "Ongoing";
            }
            else if (radioButton3.Checked)
            {
                status = "Completed";
            }
            else
            {
                MessageBox.Show("SELECT STATUS", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            SqlConnection cn = new SqlConnection("Data Source=DESKTOP-0IE4UM6;Initial Catalog=BloodDonationProject;Integrated Security=True;Encrypt=False");
            cn.Open();
            SqlCommand cmd = new SqlCommand("UPDATE Drives SET DriveName = @Name, Location = @Location, DriveDate = @Date, Status = @Status WHERE DriveID = @ID", cn);
            cmd.Parameters.AddWithValue("@Name", textBox1.Text);
            cmd.Parameters.AddWithValue("@Location", textBox4.Text);
            cmd.Parameters.AddWithValue("@Date", dateTimePicker1.Value);
            cmd.Parameters.AddWithValue("@Status", status);
            cmd.Parameters.AddWithValue("@ID", driveID);
            cmd.ExecuteNonQuery();
            cn.Close();
            MessageBox.Show("Drive updated successfully!", "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadD();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("PLEASE SELECT A DRIVE TO DELETE!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int driveID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["DriveID"].Value);
            SqlConnection cn = new SqlConnection("Data Source=DESKTOP-0IE4UM6;Initial Catalog=BloodDonationProject;Integrated Security=True;Encrypt=False");
            cn.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM Drives WHERE DriveID = @ID", cn);
            cmd.Parameters.AddWithValue("@ID", driveID);
            cmd.ExecuteNonQuery();
            cn.Close();
            MessageBox.Show("DRIVE DELETED SUCCESSFULLY", "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadD();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            string st = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(st))
            {
                MessageBox.Show("PLEASE ENTER DRIVE NAME TO SEARCH!", "INFO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            SqlConnection cn = new SqlConnection("Data Source=DESKTOP-0IE4UM6;Initial Catalog=BloodDonationProject;Integrated Security=True;Encrypt=False");
            cn.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT DriveID, DriveName, Location, DriveDate, Status FROM Drives WHERE DriveName LIKE '%' + @Search + '%' ORDER BY DriveDate ASC", cn);
            da.SelectCommand.Parameters.AddWithValue("@Search", st);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            cn.Close();
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("NO DRIVES FOUND WITH THIS NAME!", "INFO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"FOUND {dt.Rows.Count} drive(s) WITH THIS NAME", "SEARCH RESULT", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
