using System;
using System.Drawing;
using System.Windows.Forms;

namespace Movzu4Tasks
{
    public partial class Task3Form : Form
    {
        public Task3Form()
        {
            InitializeComponent();
            btnAdd.Click += BtnAdd_Click;
            btnSub.Click += BtnSub_Click;
            btnMul.Click += BtnMul_Click;
            btnDiv.Click += BtnDiv_Click;
        }

        private bool TryGetNumbers(out int a, out int b)
        {
            a = 0;
            b = 0;

            if (!int.TryParse(txtA.Text, out a) || !int.TryParse(txtB.Text, out b))
            {
                lblResult.ForeColor = Color.Red;
                lblResult.Text = "Xəbərdarlıq: Düzgün tam ədəd daxil edin!";
                return false;
            }

            lblResult.ForeColor = Color.Black;
            return true;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!TryGetNumbers(out int a, out int b)) return;
            lblResult.Text = "Nəticə: " + (a + b);
        }

        private void BtnSub_Click(object sender, EventArgs e)
        {
            if (!TryGetNumbers(out int a, out int b)) return;
            lblResult.Text = "Nəticə: " + (a - b);
        }

        private void BtnMul_Click(object sender, EventArgs e)
        {
            if (!TryGetNumbers(out int a, out int b)) return;
            lblResult.Text = "Nəticə: " + (a * b);
        }

        private void BtnDiv_Click(object sender, EventArgs e)
        {
            if (!TryGetNumbers(out int a, out int b)) return;

            if (b == 0)
            {
                lblResult.ForeColor = Color.Red;
                lblResult.Text = "Sıfıra bölmək olmaz!";
                return;
            }

            double res = (double)a / b;
            lblResult.Text = "Nəticə: " + res.ToString("0.##");
        }
    }
}