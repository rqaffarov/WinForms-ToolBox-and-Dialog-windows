namespace Movzu4Tasks
{
    partial class Task1Form
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblAge = new System.Windows.Forms.Label();
            this.numAge = new System.Windows.Forms.NumericUpDown();
            this.lblCourse = new System.Windows.Forms.Label();
            this.cmbCourse = new System.Windows.Forms.ComboBox();
            this.grpGender = new System.Windows.Forms.GroupBox();
            this.rbFemale = new System.Windows.Forms.RadioButton();
            this.rbMale = new System.Windows.Forms.RadioButton();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lstStudents = new System.Windows.Forms.ListBox();
            this.lblSelectedInfo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numAge)).BeginInit();
            this.grpGender.SuspendLayout();
            this.SuspendLayout();

            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(20, 20);
            this.lblName.Text = "Ad Soyad:";

            this.txtName.Location = new System.Drawing.Point(20, 42);
            this.txtName.Size = new System.Drawing.Size(210, 25);

            this.lblAge.AutoSize = true;
            this.lblAge.Location = new System.Drawing.Point(20, 78);
            this.lblAge.Text = "Yaş:";

            this.numAge.Location = new System.Drawing.Point(20, 100);
            this.numAge.Minimum = 16;
            this.numAge.Maximum = 70;
            this.numAge.Value = 18;
            this.numAge.Size = new System.Drawing.Size(210, 25);

            this.lblCourse.AutoSize = true;
            this.lblCourse.Location = new System.Drawing.Point(20, 136);
            this.lblCourse.Text = "Kurs:";

            this.cmbCourse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCourse.Location = new System.Drawing.Point(20, 158);
            this.cmbCourse.Size = new System.Drawing.Size(210, 25);

            this.grpGender.Controls.Add(this.rbFemale);
            this.grpGender.Controls.Add(this.rbMale);
            this.grpGender.Location = new System.Drawing.Point(20, 195);
            this.grpGender.Size = new System.Drawing.Size(210, 55);
            this.grpGender.Text = "Cins";

            this.rbMale.AutoSize = true;
            this.rbMale.Checked = true;
            this.rbMale.Location = new System.Drawing.Point(15, 24);
            this.rbMale.Text = "Kişi";

            this.rbFemale.AutoSize = true;
            this.rbFemale.Location = new System.Drawing.Point(105, 24);
            this.rbFemale.Text = "Qadın";

            this.btnAdd.Location = new System.Drawing.Point(20, 265);
            this.btnAdd.Size = new System.Drawing.Size(100, 34);
            this.btnAdd.Text = "Əlavə et";

            this.btnDelete.Location = new System.Drawing.Point(130, 265);
            this.btnDelete.Size = new System.Drawing.Size(100, 34);
            this.btnDelete.Text = "Sil";

            this.lstStudents.Location = new System.Drawing.Point(255, 20);
            this.lstStudents.Size = new System.Drawing.Size(340, 240);

            this.lblSelectedInfo.AutoSize = true;
            this.lblSelectedInfo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblSelectedInfo.Location = new System.Drawing.Point(255, 273);
            this.lblSelectedInfo.Text = "Seçilmiş tələbə: Yoxdur";

            this.ClientSize = new System.Drawing.Size(620, 325);
            this.Controls.Add(this.lblSelectedInfo);
            this.Controls.Add(this.lstStudents);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.grpGender);
            this.Controls.Add(this.cmbCourse);
            this.Controls.Add(this.lblCourse);
            this.Controls.Add(this.numAge);
            this.Controls.Add(this.lblAge);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tapşırıq 1 — Tələbə Qeydiyyat Sistemi";
            ((System.ComponentModel.ISupportInitialize)(this.numAge)).EndInit();
            this.grpGender.ResumeLayout(false);
            this.grpGender.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.NumericUpDown numAge;
        private System.Windows.Forms.Label lblCourse;
        private System.Windows.Forms.ComboBox cmbCourse;
        private System.Windows.Forms.GroupBox grpGender;
        private System.Windows.Forms.RadioButton rbMale;
        private System.Windows.Forms.RadioButton rbFemale;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.ListBox lstStudents;
        private System.Windows.Forms.Label lblSelectedInfo;
    }
}