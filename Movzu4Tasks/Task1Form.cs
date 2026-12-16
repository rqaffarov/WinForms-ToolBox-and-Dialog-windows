using System;
using System.Windows.Forms;

namespace Movzu4Tasks
{
    public partial class Task1Form : Form
    {
        public Task1Form()
        {
            InitializeComponent();
            this.Load += Task1Form_Load;
            btnAdd.Click += BtnAdd_Click;
            btnDelete.Click += BtnDelete_Click;
            lstStudents.SelectedIndexChanged += LstStudents_SelectedIndexChanged;
        }

        private void Task1Form_Load(object sender, EventArgs e)
        {
            cmbCourse.Items.AddRange(new string[] { "1-ci kurs", "2-ci kurs", "3-cü kurs", "4-cü kurs" });
            cmbCourse.SelectedIndex = 0;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Tələbənin adını daxil edin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string gender = rbMale.Checked ? "Kişi" : "Qadın";
            string studentInfo = $"{txtName.Text.Trim()} | Yaş: {numAge.Value} | {cmbCourse.SelectedItem} | {gender}";

            lstStudents.Items.Add(studentInfo);
            txtName.Clear();
            txtName.Focus();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (lstStudents.SelectedIndex == -1)
            {
                MessageBox.Show("Silmək üçün siyahıdan tələbə seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult res = MessageBox.Show("Seçilmiş tələbəni silmək istədiyinizə əminsiniz?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                lstStudents.Items.RemoveAt(lstStudents.SelectedIndex);
                lblSelectedInfo.Text = "Seçilmiş tələbə: Yoxdur";
            }
        }

        private void LstStudents_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstStudents.SelectedItem != null)
            {
                lblSelectedInfo.Text = "Seçilmiş: " + lstStudents.SelectedItem.ToString();
            }
        }
    }
}