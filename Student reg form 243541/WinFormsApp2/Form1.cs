using Microsoft.Data.SqlClient;
using System.Data;
namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (
    string.IsNullOrWhiteSpace(textBox2.Text) ||
    string.IsNullOrWhiteSpace(textBox3.Text) ||
    comboBox1.SelectedItem == null ||
    string.IsNullOrWhiteSpace(textBox4.Text) ||
    listBox1.SelectedItem == null ||
    comboBox2.SelectedItem == null ||
    comboBox3.SelectedItem == null)
            {
                MessageBox.Show("Please fill all fields before inserting.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-9CJTFOB\\SQLEXPRESS;Initial Catalog=stdb;Integrated Security=True;Trust Server Certificate=True");
            string query = "Insert InTo Student(Name, FatherName, CNIC, Gender, DOB, Address,DegreeProgram,MatricGrade,InterGrade) values ('" + textBox2.Text + "','" + textBox3.Text + "'" +
                ",'" + textBox5.Text + "','" + comboBox1.SelectedItem + "','" + dateTimePicker1.Value + "','" + textBox4.Text + "','" + listBox1.SelectedItem + "','" + comboBox2.SelectedItem + "','" + comboBox3.SelectedItem + "')";
            conn.Open();
            SqlCommand sqlCommand = new SqlCommand(query, conn);

            SqlDataReader reader = sqlCommand.ExecuteReader();


            conn.Close();
            MessageBox.Show("Insert Successfully", "Information", MessageBoxButtons.OKCancel);
        }

        private void button2_Click(object sender, EventArgs e)
        {


            int id = int.Parse(textBox1.Text);
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-9CJTFOB\\SQLEXPRESS;Initial Catalog=stdb;Integrated Security=True;Trust Server Certificate=True");

            string query = "UPDATE Student SET Name=@Name, Address=@Address, MatricGrade=@grade, InterGrade=@inter WHERE RegId=@id";

            SqlCommand sqlCommand = new SqlCommand(query, conn);


            sqlCommand.Parameters.AddWithValue("@Name", textBox2.Text);
            sqlCommand.Parameters.AddWithValue("@Address", textBox5.Text);
            sqlCommand.Parameters.AddWithValue("@grade", comboBox2.SelectedItem);
            sqlCommand.Parameters.AddWithValue("@inter", comboBox3.SelectedItem);
            sqlCommand.Parameters.AddWithValue("@id", id);

            conn.Open();
            SqlDataReader reader = sqlCommand.ExecuteReader();
            conn.Close();

            MessageBox.Show("Updated Successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-9CJTFOB\\SQLEXPRESS;Initial Catalog=stdb;Integrated Security=True;Trust Server Certificate=True");
            string query = "SELECT * FROM Student";

            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox6.Text))
            {
                MessageBox.Show("Please enter RegId to delete record.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           int id=int.Parse(textBox6.Text);

            
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this record?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                string connStr = @"Data Source=DESKTOP-9CJTFOB\SQLEXPRESS;Initial Catalog=stdb;Integrated Security=True;Trust Server Certificate=True";

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = "DELETE FROM Student WHERE RegId = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    try
                    {
                        conn.Open();
                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show("Deleted Successfully", "Message", MessageBoxButtons.OKCancel);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    
                }
            }

        }

        
    }
}
