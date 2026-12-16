using System.Drawing;
using System.Windows.Forms;

namespace Movzu4Tasks
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "Mövzu 4 — Bütün Tapşırıqlar";
            this.Size = new Size(360, 290);
            this.StartPosition = FormStartPosition.CenterScreen;

            Button b1 = new Button { Text = "Tapşırıq 1 — Tələbə Qeydiyyatı", Location = new Point(40, 25), Size = new Size(260, 40) };
            Button b2 = new Button { Text = "Tapşırıq 2 — Qeydlər Dəftəri", Location = new Point(40, 75), Size = new Size(260, 40) };
            Button b3 = new Button { Text = "Tapşırıq 3 — Kalkulyator", Location = new Point(40, 125), Size = new Size(260, 40) };
            Button b4 = new Button { Text = "Tapşırıq 4 — Test (Quiz)", Location = new Point(40, 175), Size = new Size(260, 40) };

            b1.Click += (s, e) => new Task1Form().ShowDialog();
            b2.Click += (s, e) => new Task2Form().ShowDialog();
            b3.Click += (s, e) => new Task3Form().ShowDialog();
            b4.Click += (s, e) => new Task4Form().ShowDialog();

            this.Controls.AddRange(new Control[] { b1, b2, b3, b4 });
        }
    }
}