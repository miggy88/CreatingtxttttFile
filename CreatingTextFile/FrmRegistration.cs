using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CreatingTextFile
{
    public partial class FrmRegistration : Form
    {
        public FrmRegistration()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {

            string studentNo = txtStudentNo.Text;
            string fileName = studentNo + ".txt";

            string docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string filePath = Path.Combine(docPath, fileName);

            string[] registrationData = new string[]
            {
                    "Student No.:" + studentNo,
                    "Full Name:" + txtLastName.Text + ", " + txtFirstName.Text + ", " + txtMI.Text + ".",
                    "Program: " + cmbProgram.Text, 
                    "Gender: " + cmbGender.Text,   
                    "Age: " + txtAge.Text,
                    "Birthday: " + dtpBirthday.Value.ToString("yyyy-MM-dd"),
                    "Contact No.:" + txtContactNo.Text
            };

            try
            {
                // Use StreamWriter to create the file and write the contents.
                using (StreamWriter outputFile = new StreamWriter(filePath))
                {
                    foreach (string line in registrationData)
                    {
                        outputFile.WriteLine(line);
                    }
                }

                // Optional: Show a message box confirming success.
                MessageBox.Show("Registration data successfully saved to: " + filePath,
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Optional: Handle file writing errors.
                MessageBox.Show("An error occurred while saving the file: " + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }
    }
    }

