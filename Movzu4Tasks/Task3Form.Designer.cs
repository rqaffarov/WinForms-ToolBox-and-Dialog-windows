namespace Movzu4Tasks
{
    partial class Task3Form
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblA = new System.Windows.Forms.Label();
            this.txtA = new System.Windows.Forms.TextBox();
            this.lblB = new System.Windows.Forms.Label();
            this.txtB = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSub = new System.Windows.Forms.Button();
            this.btnMul = new System.Windows.Forms.Button();
            this.btnDiv = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.lblA.AutoSize = true;
            this.lblA.Location = new System.Drawing.Point(25, 25);
            this.lblA.Text = "Birinci ədəd (A):";

            this.txtA.Location = new System.Drawing.Point(25, 48);
            this.txtA.Size = new System.Drawing.Size(260, 25);

            this.lblB.AutoSize = true;
            this.lblB.Location = new System.Drawing.Point(25, 85);
            this.lblB.Text = "İkinci ədəd (B):";

            this.txtB.Location = new System.Drawing.Point(25, 108);
            this.txtB.Size = new System.Drawing.Size(260, 25);

            this.btnAdd.Location = new System.Drawing.Point(25, 150);
            this.btnAdd.Size = new System.Drawing.Size(58, 38);
            this.btnAdd.Text = "+";

            this.btnSub.Location = new System.Drawing.Point(92, 150);
            this.btnSub.Size = new System.Drawing.Size(58, 38);
            this.btnSub.Text = "−";

            this.btnMul.Location = new System.Drawing.Point(160, 150);
            this.btnMul.Size = new System.Drawing.Size(58, 38);
            this.btnMul.Text = "×";

            this.btnDiv.Location = new System.Drawing.Point(227, 150);
            this.btnDiv.Size = new System.Drawing.Size(58, 38);
            this.btnDiv.Text = "÷";

            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblResult.Location = new System.Drawing.Point(25, 208);
            this.lblResult.Text = "Nəticə: -";

            this.ClientSize = new System.Drawing.Size(315, 255);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnDiv);
            this.Controls.Add(this.btnMul);
            this.Controls.Add(this.btnSub);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtB);
            this.Controls.Add(this.lblB);
            this.Controls.Add(this.txtA);
            this.Controls.Add(this.lblA);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tapşırıq 3 — Kalkulyator";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblA;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.Label lblB;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSub;
        private System.Windows.Forms.Button btnMul;
        private System.Windows.Forms.Button btnDiv;
        private System.Windows.Forms.Label lblResult;
    }
}