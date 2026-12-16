using System;
using System.IO;
using System.Windows.Forms;

namespace Movzu4Tasks
{
    public partial class Task2Form : Form
    {
        private bool _isModified = false;

        public Task2Form()
        {
            InitializeComponent();
            txtContent.TextChanged += TxtContent_TextChanged;
            newMenuItem.Click += NewMenuItem_Click;
            openMenuItem.Click += OpenMenuItem_Click;
            saveMenuItem.Click += SaveMenuItem_Click;
            exitMenuItem.Click += ExitMenuItem_Click;
            fontMenuItem.Click += FontMenuItem_Click;
            colorMenuItem.Click += ColorMenuItem_Click;
        }

        private void TxtContent_TextChanged(object sender, EventArgs e)
        {
            _isModified = true;
            lblCharCount.Text = "Simvol sayı: " + txtContent.Text.Length;
        }

        private bool SaveFile()
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Mətn faylları (*.txt)|*.txt|Bütün fayllar (*.*)|*.*";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, txtContent.Text);
                    _isModified = false;
                    return true;
                }
            }
            return false;
        }

        private bool CheckUnsavedChanges()
        {
            if (!_isModified) return true;

            DialogResult res = MessageBox.Show("Saxlamaq istəyirsiniz?", "Qeydlər Dəftəri", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
                return SaveFile();
            if (res == DialogResult.No)
                return true;

            return false; // Cancel
        }

        private void NewMenuItem_Click(object sender, EventArgs e)
        {
            if (!CheckUnsavedChanges()) return;
            txtContent.Clear();
            _isModified = false;
        }

        private void OpenMenuItem_Click(object sender, EventArgs e)
        {
            if (!CheckUnsavedChanges()) return;

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Mətn faylları (*.txt)|*.txt|Bütün fayllar (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtContent.Text = File.ReadAllText(ofd.FileName);
                    _isModified = false;
                }
            }
        }

        private void SaveMenuItem_Click(object sender, EventArgs e)
        {
            SaveFile();
        }

        private void ExitMenuItem_Click(object sender, EventArgs e)
        {
            if (CheckUnsavedChanges())
                this.Close();
        }

        private void FontMenuItem_Click(object sender, EventArgs e)
        {
            using (FontDialog fd = new FontDialog())
            {
                fd.Font = txtContent.Font;
                if (fd.ShowDialog() == DialogResult.OK)
                    txtContent.Font = fd.Font;
            }
        }

        private void ColorMenuItem_Click(object sender, EventArgs e)
        {
            using (ColorDialog cd = new ColorDialog())
            {
                cd.Color = txtContent.ForeColor;
                if (cd.ShowDialog() == DialogResult.OK)
                    txtContent.ForeColor = cd.Color;
            }
        }
    }
}