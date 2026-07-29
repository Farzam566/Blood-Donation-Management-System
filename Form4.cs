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
using System.Xml.Linq;
namespace BloodDonationMGS
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            panel1.Paint += (s, e) => {
                ControlPaint.DrawBorder(e.Graphics, panel1.ClientRectangle,
                    Color.Black, 5, ButtonBorderStyle.Solid,
                    Color.Black, 5, ButtonBorderStyle.Solid,
                    Color.Black, 5, ButtonBorderStyle.Solid,
                    Color.Black, 5, ButtonBorderStyle.Solid);
            };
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
            LoadAllDonors();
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
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }
        private void Form4_Load(object sender, EventArgs e)
        {
        }
        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text)|| string.IsNullOrEmpty(textBox4.Text) || string.IsNullOrEmpty(textBox5.Text) || string.IsNullOrEmpty(textBox6.Text)) {
                MessageBox.Show("PLEASE FILL ALL REQUIRED INFORMATION", "ERROR!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (string.IsNullOrWhiteSpace(comboBox1.Text))
            {
                MessageBox.Show("PLEASE SELECT BLOOD TYPE", "ERROR!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (dateTimePicker1.Value > DateTime.Now)
            {
                MessageBox.Show("BAAAAAZ AJA");
                return;
            }
            int age = DateTime.Now.Year - dateTimePicker1.Value.Year;
            if (age < 18)
            {
                MessageBox.Show("DONOR MUST BE 18 YEARS OLD");
                return;
            }
            SqlConnection cn = new SqlConnection("Data Source=DESKTOP-0IE4UM6;Initial Catalog=BloodDonationProject;Integrated Security=True;Encrypt=False");
            cn.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO Donors (Name, DOB, BloodGroup, Phone, Email, Hemoglobin, MedicalHistory,Deljgr) VALUES (@Name, @DOB, @BloodGroup, @Phone, @Email, @Hemoglobin, @MedicalHistory,1)",cn);
            cmd.Parameters.AddWithValue("@Name",textBox1.Text);
            cmd.Parameters.AddWithValue("@DOB", dateTimePicker1.Value);
            cmd.Parameters.AddWithValue("@BloodGroup", comboBox1.Text);
            cmd.Parameters.AddWithValue("@Phone", textBox4.Text);
            cmd.Parameters.AddWithValue("@Email", textBox5.Text);
            cmd.Parameters.AddWithValue("@Hemoglobin", textBox6.Text);
            cmd.Parameters.AddWithValue("@MedicalHistory", textBox2.Text);
            cmd.ExecuteNonQuery();
            cn.Close();
            MessageBox.Show("DONOR ADDED SUCCESSFULLY","DONOR ADDED",MessageBoxButtons.OK,MessageBoxIcon.Information);
            LoadAllDonors();

        }
        private void LoadAllDonors()
        {
            SqlConnection cn = new SqlConnection("Data Source=DESKTOP-0IE4UM6;Initial Catalog=BloodDonationProject;Integrated Security=True;Encrypt=False");
            cn.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT DonorID, Name, DOB, BloodGroup, Phone, Email, Hemoglobin, MedicalHistory FROM Donors WHERE Deljgr = 1", cn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            cn.Close();
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int donorID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["DonorID"].Value);
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text) || string.IsNullOrEmpty(textBox4.Text) || string.IsNullOrEmpty(textBox5.Text) || string.IsNullOrEmpty(textBox6.Text))
            {
                MessageBox.Show("PLEASE FILL ALL REQUIRED INFORMATION", "ERROR!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (string.IsNullOrWhiteSpace(comboBox1.Text))
            {
                MessageBox.Show("PLEASE SELECT BLOOD TYPE", "ERROR!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (dateTimePicker1.Value > DateTime.Now)
            {
                MessageBox.Show("BAAAAAZ AJA");
                return;
            }
            int age = DateTime.Now.Year - dateTimePicker1.Value.Year;
            if (age < 18)
            {
                MessageBox.Show("DONOR MUST BE 18 YEARS OLD");
                return;
            }
            SqlConnection cn = new SqlConnection("Data Source=DESKTOP-0IE4UM6;Initial Catalog=BloodDonationProject;Integrated Security=True;Encrypt=False");
            cn.Open();
            SqlCommand cmd = new SqlCommand("UPDATE Donors SET Name=@Name, DOB=@DOB, BloodGroup=@BloodGroup, Phone=@Phone, Email=@Email, Hemoglobin=@Hemoglobin, MedicalHistory=@MedicalHistory WHERE DonorID=@ID", cn);
            cmd.Parameters.AddWithValue("@Name", textBox1.Text);
            cmd.Parameters.AddWithValue("@DOB", dateTimePicker1.Value);
            cmd.Parameters.AddWithValue("@BloodGroup", comboBox1.Text);
            cmd.Parameters.AddWithValue("@Phone", textBox4.Text);
            cmd.Parameters.AddWithValue("@Email", textBox5.Text);
            cmd.Parameters.AddWithValue("@Hemoglobin", textBox6.Text);
            cmd.Parameters.AddWithValue("@MedicalHistory", textBox2.Text);
            cmd.Parameters.AddWithValue("@ID", donorID);
            cmd.ExecuteNonQuery();
            cn.Close();
            MessageBox.Show("DONOR'S INFO SUCCESSFULLY UPDATED", "DONOR UPDATED", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadAllDonors();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            int donorID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["DonorID"].Value);
            SqlConnection cn = new SqlConnection("Data Source=DESKTOP-0IE4UM6;Initial Catalog=BloodDonationProject;Integrated Security=True;Encrypt=False");
            cn.Open();
            SqlCommand cmd = new SqlCommand("UPDATE Donors SET Deljgr = 0 WHERE DonorID = @ID", cn);
            cmd.Parameters.AddWithValue("@ID", donorID);
            cmd.ExecuteNonQuery();
            cn.Close();
            MessageBox.Show("DONOR REMOVED SUCCESSFULLY", "DONOR REMOVED", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadAllDonors();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text.Trim();
            string bloodGroup = comboBox1.SelectedItem?.ToString();
            string phone = textBox4.Text.Trim();
            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(phone) && (string.IsNullOrEmpty(bloodGroup) || bloodGroup == "Select Blood Group"))
            {
                MessageBox.Show("Please enter Name, Phone, or select Blood Group to search!", "INFO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string query = "SELECT DonorID, Name, DOB, BloodGroup, Phone, Email, Hemoglobin, MedicalHistory FROM Donors WHERE Deljgr=1";
            SqlConnection cn = new SqlConnection("Data Source=DESKTOP-0IE4UM6;Initial Catalog=BloodDonationProject;Integrated Security=True;Encrypt=False");
            if (!string.IsNullOrEmpty(name))
            {
                query += " AND Name LIKE '%' + @Name + '%'";
            }
            if (!string.IsNullOrEmpty(phone))
            {
                query += " AND Phone LIKE '%' + @Phone + '%'";
            }
            if (!string.IsNullOrEmpty(bloodGroup) && bloodGroup != "Select Blood Group")
            {
                query += " AND BloodGroup = @BloodGroup";
            }
            SqlDataAdapter da = new SqlDataAdapter(query, cn);

            if (!string.IsNullOrEmpty(name))
            {
                da.SelectCommand.Parameters.AddWithValue("@Name", name);
            }
            if (!string.IsNullOrEmpty(phone))
            {
                da.SelectCommand.Parameters.AddWithValue("@Phone", phone);
            }
            if (!string.IsNullOrEmpty(bloodGroup) && bloodGroup != "Select Blood Group")
            {
                da.SelectCommand.Parameters.AddWithValue("@BloodGroup", bloodGroup);
            }
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            cn.Close();
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("No donors found!", "INFO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"Found {dt.Rows.Count} donor(s)!", "SEARCH RESULT", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }
    }
}
