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
using BloodDonationMGS;

namespace BloodDonationMGS
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
            LoadDonors();
            golugolu(button1);
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            LoadDonationHistory();
            panel1.Paint += (s, e) => {
                ControlPaint.DrawBorder(e.Graphics, panel1.ClientRectangle,
                    Color.Black, 5, ButtonBorderStyle.Solid,
                    Color.Black, 5, ButtonBorderStyle.Solid,
                    Color.Black, 5, ButtonBorderStyle.Solid,
                    Color.Black, 5, ButtonBorderStyle.Solid);
            };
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
        private void LoadDonors()
        {
            SqlConnection cn = new SqlConnection("Data Source=DESKTOP-0IE4UM6;Initial Catalog=BloodDonationProject;Integrated Security=True;Encrypt=False");
            cn.Open();
            SqlCommand cmd = new SqlCommand("SELECT DonorID, Name, BloodGroup FROM Donors WHERE Deljgr = 1", cn);
            SqlDataReader reader = cmd.ExecuteReader();

            comboBox1.Items.Clear();
            while (reader.Read())
            {
                oldDonorMasla donor = new oldDonorMasla();
                donor.DonorID = Convert.ToInt32(reader["DonorID"]);
                donor.Name = reader["Name"].ToString();
                donor.BloodGroup = reader["BloodGroup"].ToString();

                comboBox1.Items.Add(donor);
            }
            reader.Close();
            cn.Close();

            if (comboBox1.Items.Count > 0)
            {
                comboBox1.SelectedIndex = 0;
            }
        }
        private int GetSelectedDonorID()
        {
            if (comboBox1.SelectedIndex == -1)
            {
                return -1;
            }

            oldDonorMasla selected = (oldDonorMasla)comboBox1.SelectedItem;
            return selected.DonorID;
        }
        private void LoadDonationHistory()
        {

            int donorID = GetSelectedDonorID();
            if (donorID == -1)
            {
                dataGridView1.DataSource = null;
                return;
            }
            SqlConnection cn = new SqlConnection("Data Source=DESKTOP-0IE4UM6;Initial Catalog=BloodDonationProject;Integrated Security=True;Encrypt=False");
            cn.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT DonationID, DonorID, DonationDate, Units, CampLocation FROM Donations ORDER BY DonationDate DESC", cn);
            da.SelectCommand.Parameters.AddWithValue("@DonorID", donorID);

            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            cn.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form5_Load(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("PLEASE SELECT A DONOR!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("PLEASE ENTER CAMP LOCATION!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int donorID = GetSelectedDonorID();
            SqlConnection cn = new SqlConnection("Data Source=DESKTOP-0IE4UM6;Initial Catalog=BloodDonationProject;Integrated Security=True;Encrypt=False");
            cn.Open();
            SqlCommand cmdCheck = new SqlCommand("SELECT DOB, Hemoglobin, LastDonationDate,MedicalHistory FROM Donors WHERE DonorID = @ID", cn);
            cmdCheck.Parameters.AddWithValue("@ID", donorID);
            SqlDataReader reader = cmdCheck.ExecuteReader();

            if (reader.Read())
            {
                DateTime dob = Convert.ToDateTime(reader["DOB"]);
                int age = DateTime.Now.Year - dob.Year;
                if (age < 18 || age > 60)
                {
                    MessageBox.Show("DONOR IS NOT ELIGIBLE! AGE MUST BE BETWEEN 18-60.", "NOT ELIGIBLE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    reader.Close();
                    cn.Close();
                    return;
                }

                decimal hemoglobin = Convert.ToDecimal(reader["Hemoglobin"]);
                if (hemoglobin < 12.5m)
                {
                    MessageBox.Show("DONOR IS NOT ELIGIBLE! HEMOGLOBIN IS TOO LOW.", "NOT ELIGIBLE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    reader.Close();
                    cn.Close();
                    return;
                }
                string medicalHistory = reader["MedicalHistory"].ToString();
                if (!string.IsNullOrEmpty(medicalHistory) && medicalHistory.Trim().ToUpper() != "NONE" && medicalHistory.Trim().ToUpper() != "NULL" && medicalHistory.Trim().ToUpper() != "NA")
                {
                    MessageBox.Show("DONOR IS NOT ELIGIBLE DUE TO MEDICAL HISTORY!.","NOT ELIGIBLE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    reader.Close();
                    cn.Close();
                    return;
                }

                if (reader["LastDonationDate"] != DBNull.Value)
                {
                    DateTime lastDonation = Convert.ToDateTime(reader["LastDonationDate"]);
                    int daysGap = (DateTime.Now.Date - lastDonation.Date).Days;
                    if (daysGap < 56)
                    {
                        int daysToWait = 56 - daysGap;
                        MessageBox.Show($"DONOR IS NOT ELIGIBLE! WAIT {daysToWait} DAYS TO DONATE AGAIN.", "NOT ELIGIBLE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        reader.Close();
                        cn.Close();
                        return;
                    }
                }

                reader.Close();
                SqlCommand cmdDonation = new SqlCommand("INSERT INTO Donations (DonorID, DonationDate, Units, CampLocation, Status) VALUES (@DonorID, @Date, 1, @Location, 'Success')", cn);
                cmdDonation.Parameters.AddWithValue("@DonorID", donorID);
                cmdDonation.Parameters.AddWithValue("@Date", DateTime.Now.Date);
                cmdDonation.Parameters.AddWithValue("@Location", textBox1.Text);
                cmdDonation.ExecuteNonQuery();

                SqlCommand cmdUpdate = new SqlCommand("UPDATE Donors SET LastDonationDate = @Date WHERE DonorID = @ID", cn);
                cmdUpdate.Parameters.AddWithValue("@Date", DateTime.Now.Date);
                cmdUpdate.Parameters.AddWithValue("@ID", donorID);
                cmdUpdate.ExecuteNonQuery();

                SqlCommand cmdBlood = new SqlCommand("SELECT BloodGroup FROM Donors WHERE DonorID = @ID", cn);
                cmdBlood.Parameters.AddWithValue("@ID", donorID);
                string bloodGroup = cmdBlood.ExecuteScalar().ToString();

                SqlCommand cmdInventory = new SqlCommand("INSERT INTO BloodInventory (DonorID, BloodGroup, Units, ExpiryDate, Status) VALUES (@DonorID, @BloodGroup, 1, @Expiry, 'Available')", cn);
                cmdInventory.Parameters.AddWithValue("@DonorID", donorID);
                cmdInventory.Parameters.AddWithValue("@BloodGroup", bloodGroup);
                cmdInventory.Parameters.AddWithValue("@Expiry", DateTime.Now.AddDays(35));
                cmdInventory.ExecuteNonQuery();

                cn.Close();

                MessageBox.Show("Donation recorded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                textBox1.Text = "";

                LoadDonationHistory();
            }
            else
            {
                reader.Close();
                cn.Close();
                MessageBox.Show("Donor not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDonationHistory();
        }
    }
}

