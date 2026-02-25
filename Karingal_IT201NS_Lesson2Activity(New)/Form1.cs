using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Karingal_IT201NS_Lesson2Activity_New_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtStudentNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtScholar_Click(object sender, EventArgs e)
        {

        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    pictureBox1.Image = Image.FromFile(dlg.FileName);
                    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBoxPrograms.Items.AddRange(new string[] 
            { 
                "Civil Engineering", 
                "Electronics Engineering", 
                "Electrical Engineering", 
                "Computer Engineering", 
                "Industrial Engineering" 
            });
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox16_TextChanged(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void comboBoxPrograms_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnNewCancel_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls) 
            { 
                if (c is TextBox tb) 
                { tb.Clear(); 
                } 
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            dgvCourses.Rows.Add(
                txtCourseNumber.Text,
                txtCourseCode.Text,
                txtCourseDescription.Text,
                txtUnitLecture.Text,
                txtUnitLaboratory.Text,
                txtCreditUnits.Text,
                txtTime.Text,
                txtDay.Text,

            listBoxTotalTuitionFee.Items.Add(txtTotalTuitionFee.Text)); 
            listBoxTotalMiscFee.Items.Add(txtTotalMiscFee.Text); 
            listBoxLabFee.Items.Add(txtLabFee.Text); 
            listBoxCiscoLabFee.Items.Add(txtCiscoLabFee.Text); 
            listBoxExamBookletFee.Items.Add(txtExamBookletFee.Text); 
            listBoxTotalNumberOfUnits.Items.Add(txtTotalNumberOfUnits.Text); 
            listBoxTotalTuitionAndFee.Items.Add(txtTotalTuitionAndFee.Text);

            MessageBox.Show("Record submitted successfully.");
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox6_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBoxCiscoLabFee_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
