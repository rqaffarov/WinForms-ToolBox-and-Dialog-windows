using System;
using System.Windows.Forms;

namespace Movzu4Tasks
{
    public partial class Task4Form : Form
    {
        private string[] _questions = new string[]
        {
            "1. C#-da tam ədədləri saxlamaq üçün hansı tip istifadə olunur?",
            "2. Mətni təhlükəsiz şəkildə tam ədədə çevirən metod hansıdır?",
            "3. WinForms-da istifadəçiyə sual və Bəli/Xeyr seçimi verən pəncərə hansıdır?",
            "4. Fayl seçmək üçün hansı dialoq pəncərəsindən istifadə olunur?",
            "5. Yalnız bir variant seçməyə imkan verən WinForms elementi hansıdır?"
        };

        private string[,] _options = new string[,]
        {
            { "string", "int", "bool", "char" },
            { "int.TryParse", "Convert.ToBoolean", "ToString", "ReadLine" },
            { "FontDialog", "ColorDialog", "MessageBox", "StatusStrip" },
            { "SaveFileDialog", "OpenFileDialog", "FolderBrowserDialog", "PrintDialog" },
            { "CheckBox", "ListBox", "RadioButton", "TextBox" }
        };

        private int[] _correctAnswers = new int[] { 1, 0, 2, 1, 2 }; // 0-dan başlayan indekslər
        private int _currentIndex = 0;
        private int _score = 0;

        public Task4Form()
        {
            InitializeComponent();
            this.Load += (s, e) => LoadQuestion(0);
            btnNext.Click += BtnNext_Click;
        }

        private void LoadQuestion(int index)
        {
            lblProgress.Text = $"Sual {index + 1} / {_questions.Length}";
            progressBar1.Value = index + 1;

            lblQuestion.Text = _questions[index];
            rbOpt1.Text = _options[index, 0];
            rbOpt2.Text = _options[index, 1];
            rbOpt3.Text = _options[index, 2];
            rbOpt4.Text = _options[index, 3];

            rbOpt1.Checked = false;
            rbOpt2.Checked = false;
            rbOpt3.Checked = false;
            rbOpt4.Checked = false;

            btnNext.Text = (index == _questions.Length - 1) ? "Bitir" : "Növbəti";
        }

        private int GetSelectedOption()
        {
            if (rbOpt1.Checked) return 0;
            if (rbOpt2.Checked) return 1;
            if (rbOpt3.Checked) return 2;
            if (rbOpt4.Checked) return 3;
            return -1;
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            int selected = GetSelectedOption();
            if (selected == -1)
            {
                MessageBox.Show("Zəhmət olmasa cavab variantlarından birini seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selected == _correctAnswers[_currentIndex])
                _score++;

            _currentIndex++;

            if (_currentIndex < _questions.Length)
            {
                LoadQuestion(_currentIndex);
            }
            else
            {
                DialogResult res = MessageBox.Show(
                    $"Test bitdi! Topladığınız bal: {_score} / {_questions.Length}\n\nYenidən başlamaq istəyirsiniz?",
                    "Nəticə",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (res == DialogResult.Yes)
                {
                    _currentIndex = 0;
                    _score = 0;
                    LoadQuestion(0);
                }
                else
                {
                    this.Close();
                }
            }
        }
    }
}