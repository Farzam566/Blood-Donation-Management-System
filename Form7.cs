using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
namespace BloodDonationMGS
{
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
            panel2.Paint += (s, e) => {
                ControlPaint.DrawBorder(e.Graphics, panel2.ClientRectangle,
                    Color.Black, 5, ButtonBorderStyle.Solid,
                    Color.Black, 5, ButtonBorderStyle.Solid,
                    Color.Black, 5, ButtonBorderStyle.Solid,
                    Color.Black, 5, ButtonBorderStyle.Solid);
            };
            golugolu(button1);
            golugolu(button2);
            golugolu(button3);
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.FlatAppearance.BorderSize = 0;
            loadReq();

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
        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form7_Load(object sender, EventArgs e)
        {

        }
        private void  loadReq()
        {
            SqlConnection cn = new SqlConnection("Data Source=DESKTOP-0IE4UM6;Initial Catalog=BloodDonationProject;Integrated Security=True;Encrypt=False");
            cn.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT RequestID, HospitalName, Phone, BloodGroup, UnitsNeeded FROM HospitalRequests WHERE Status = 'Pending'", cn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            cn.Close();
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(textBox1.Text) || String.IsNullOrEmpty(textBox4.Text))
            {
                MessageBox.Show("PLEASE FILL ALL REQUIRED INFORMATION", "ERROR!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("PLEASE SELECT A BLOOD GROUP", "ERROR!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (numericUpDown1.Value==0)
            {
                MessageBox.Show("MINIMUM REQUIREMENT IS 1 UNIT", "ERROR!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            SqlConnection cn = new SqlConnection("Data Source=DESKTOP-0IE4UM6;Initial Catalog=BloodDonationProject;Integrated Security=True;Encrypt=False");
            cn.Open();
            SqlCommand cmd=new SqlCommand("INSERT INTO HospitalRequests(HospitalName, Phone, BloodGroup, UnitsNeeded, Status) VALUES(@Name, @Phone, @BloodGroup, @Units, 'Pending')",cn);
            cmd.Parameters.AddWithValue("@Name", textBox1.Text);
            cmd.Parameters.AddWithValue("@Phone", textBox4.Text);
            cmd.Parameters.AddWithValue("@BloodGroup", comboBox1.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@Units", (int)numericUpDown1.Value);
            cmd.ExecuteNonQuery();
            cn.Close();
            MessageBox.Show("REQUEST CREATED SUCCESSFULLY!", "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
            loadReq();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("PLEASE SELECT A REQUEST!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int requestID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["RequestID"].Value);
            string bloodGroup = dataGridView1.CurrentRow.Cells["BloodGroup"].Value.ToString();
            int unitsNeeded = Convert.ToInt32(dataGridView1.CurrentRow.Cells["UnitsNeeded"].Value);

            SqlConnection cn = new SqlConnection("Data Source=DESKTOP-0IE4UM6;Initial Catalog=BloodDonationProject;Integrated Security=True;Encrypt=False");
            cn.Open();
            SqlCommand cmd = new SqlCommand("SELECT ISNULL(SUM(Units), 0) FROM BloodInventory WHERE BloodGroup = @BloodGroup AND Status = 'Available' AND ExpiryDate > GETDATE()", cn);
            cmd.Parameters.AddWithValue("@BloodGroup", bloodGroup);
            int availableUnits = (int)cmd.ExecuteScalar();
            cn.Close();
            if (availableUnits >= unitsNeeded)
            {
                MessageBox.Show($"BLOOD GROUP: {bloodGroup}\n AVAILABLE: {availableUnits} UNITS\n NEEDED: {unitsNeeded} UNITS\n\n REQUEST CAN BE FULLFILLED.",  "AVAILABLE", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($" BLOOD GROUP: {bloodGroup}\n AVAIlABLE: {availableUnits} UNITS\n NEEDED: {unitsNeeded} units\n\n REQUEST CANNOT BE FULLFILLED! SHORTAGE OF {unitsNeeded - availableUnits} UNITS.","NOT AVAILABLE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("PLEASE SELECT A REQUEST!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int requestID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["RequestID"].Value);
            string bloodGroup = dataGridView1.CurrentRow.Cells["BloodGroup"].Value.ToString();
            int unitsNeeded = Convert.ToInt32(dataGridView1.CurrentRow.Cells["UnitsNeeded"].Value);

            SqlConnection cn = new SqlConnection("Data Source=DESKTOP-0IE4UM6;Initial Catalog=BloodDonationProject;Integrated Security=True;Encrypt=False");
            cn.Open();
            SqlCommand cmd = new SqlCommand("SELECT ISNULL(SUM(Units), 0) FROM BloodInventory WHERE BloodGroup = @BloodGroup AND Status = 'Available' AND ExpiryDate > GETDATE()", cn);
            cmd.Parameters.AddWithValue("@BloodGroup", bloodGroup);
            int availableUnits = (int)cmd.ExecuteScalar();
            if (availableUnits < unitsNeeded)
            {
                MessageBox.Show($" BLOOD GROUP: {bloodGroup}\n AVAIlABLE: {availableUnits} UNITS\n NEEDED: {unitsNeeded} units\n\n REQUEST CANNOT BE FULLFILLED! SHORTAGE OF {unitsNeeded - availableUnits} UNITS.", "NOT AVAILABLE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SqlCommand cmdUpdate = new SqlCommand("UPDATE HospitalRequests SET Status = 'Fulfilled' WHERE RequestID = @ID", cn);
            cmdUpdate.Parameters.AddWithValue("@ID", requestID);
            cmdUpdate.ExecuteNonQuery();
            SqlCommand cmdInventory = new SqlCommand(@"UPDATE TOP (@Units) BloodInventory SET Status = 'Used' WHERE BloodGroup = @BloodGroup AND Status = 'Available' AND ExpiryDate > GETDATE()", cn);
            cmdInventory.Parameters.AddWithValue("@Units", unitsNeeded);
            cmdInventory.Parameters.AddWithValue("@BloodGroup", bloodGroup);
            int updated = cmdInventory.ExecuteNonQuery();
            cn.Close();
            loadReq();
            MessageBox.Show("REQUEST SUCCESSFULLY FULLFILLED.", "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
