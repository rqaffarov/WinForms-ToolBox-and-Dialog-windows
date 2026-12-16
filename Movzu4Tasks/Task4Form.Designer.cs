namespace Movzu4Tasks
{
    partial class Task4Form
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblProgress = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.lblQuestion = new System.Windows.Forms.Label();
            this.grpOptions = new System.Windows.Forms.GroupBox();
            this.rbOpt4 = new System.Windows.Forms.RadioButton();
            this.rbOpt3 = new System.Windows.Forms.RadioButton();
            this.rbOpt2 = new System.Windows.Forms.RadioButton();
            this.rbOpt1 = new System.Windows.Forms.RadioButton();
            this.btnNext = new System.Windows.Forms.Button();
            this.grpOptions.SuspendLayout();
            this.SuspendLayout();

            this.lblProgress.AutoSize = true;
            this.lblProgress.Location = new System.Drawing.Point(25, 18);
            this.lblProgress.Text = "Sual 1 / 5";

            this.progressBar1.Location = new System.Drawing.Point(25, 42);
            this.progressBar1.Maximum = 5;
            this.progressBar1.Size = new System.Drawing.Size(450, 20);
            this.progressBar1.Value = 1;

            this.lblQuestion.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblQuestion.Location = new System.Drawing.Point(25, 78);
            this.lblQuestion.Size = new System.Drawing.Size(450, 45);
            this.lblQuestion.Text = "Sual mətni";

            this.grpOptions.Controls.Add(this.rbOpt4);
            this.grpOptions.Controls.Add(this.rbOpt3);
            this.grpOptions.Controls.Add(this.rbOpt2);
            this.grpOptions.Controls.Add(this.rbOpt1);
            this.grpOptions.Location = new System.Drawing.Point(25, 130);
            this.grpOptions.Size = new System.Drawing.Size(450, 165);
            this.grpOptions.Text = "Cavab variantları";

            this.rbOpt1.AutoSize = true;
            this.rbOpt1.Location = new System.Drawing.Point(20, 30);
            this.rbOpt1.Text = "Variant A";

            this.rbOpt2.AutoSize = true;
            this.rbOpt2.Location = new System.Drawing.Point(20, 62);
            this.rbOpt2.Text = "Variant B";

            this.rbOpt3.AutoSize = true;
            this.rbOpt3.Location = new System.Drawing.Point(20, 94);
            this.rbOpt3.Text = "Variant C";

            this.rbOpt4.AutoSize = true;
            this.rbOpt4.Location = new System.Drawing.Point(20, 126);
            this.rbOpt4.Text = "Variant D";

            this.btnNext.Location = new System.Drawing.Point(355, 310);
            this.btnNext.Size = new System.Drawing.Size(120, 36);
            this.btnNext.Text = "Növbəti";

            this.ClientSize = new System.Drawing.Size(500, 365);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.grpOptions);
            this.Controls.Add(this.lblQuestion);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.lblProgress);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tapşırıq 4 — Test (Quiz)";
            this.grpOptions.ResumeLayout(false);
            this.grpOptions.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.GroupBox grpOptions;
        private System.Windows.Forms.RadioButton rbOpt1;
        private System.Windows.Forms.RadioButton rbOpt2;
        private System.Windows.Forms.RadioButton rbOpt3;
        private System.Windows.Forms.RadioButton rbOpt4;
        private System.Windows.Forms.Button btnNext;
    }
}