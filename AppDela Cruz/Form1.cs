using System;
using System.Linq;
using System.Windows.Forms;

namespace AppDela_Cruz
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void AddRecordbtn_Click(object sender, EventArgs e)
        {

            try
            {
                string studentID = textBox1.Text;
                string studentName = txtStudentName.Text;

                double quiz = double.Parse(txtQuiz.Text);
                double activity = double.Parse(txtActivity.Text);
                double exam = double.Parse(txtExam.Text);


                if (quiz < 0 || quiz > 100)
                    throw new InvalidGradeException(quiz);

                if (activity < 0 || activity > 100)
                    throw new InvalidGradeException(activity);

                if (exam < 0 || exam > 100)
                    throw new InvalidGradeException(exam);

                double average = (quiz + activity + exam) / 3;
                dataGridView1.Rows.Add(studentID, studentName, quiz, activity, exam, average);

            }
            catch (InvalidGradeException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric grades.");
            }
            catch (Exception)
            {
                MessageBox.Show("An unexpected error occurred.");
            }
            finally
            {
                lblStatus.Text = "Add - Record attempted.";
            }
        }
        private void textBox1_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            string id = textBox1.Text.Trim();

            // must be non-empty and exactly 7 digits
            if (string.IsNullOrEmpty(id) || id.Length != 7 || !id.All(char.IsDigit))
            {
                errorProvider1.SetError(textBox1, "Student ID must be 7 digits.");
                e.Cancel = true; // blocks focus from moving away
            }
            else
            {
                errorProvider1.SetError(textBox1, ""); // clears the error icon
            }
        }

        private void txtStudentName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtExam_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!double.TryParse(txtExam.Text, out double exam) || exam < 0 || exam > 100)
            {
                errorProvider1.SetError(txtExam, "Exam grade must be between 0 and 100.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtExam, "");
            }
        }
    }
}

