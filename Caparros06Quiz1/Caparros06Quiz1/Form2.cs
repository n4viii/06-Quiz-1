using System;
using System.Windows.Forms;

namespace WindowsFormsAppArrays
{
    public partial class FormPart2 : Form
    {
        private readonly string[,] _letters =
        {
            { "A", "B", "C" },
            { "D", "E", "F" }
        };

        public FormPart2()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;

            btnNavPart2.Enabled = false;
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            dgvArray.Columns.Clear();
            dgvArray.Rows.Clear();

            for (int c = 0; c < 3; c++)
                dgvArray.Columns.Add($"col{c}", $"Col {c + 1}");

            dgvArray.Rows.Add(2);

            for (int r = 0; r < 2; r++)
                for (int c = 0; c < 3; c++)
                    dgvArray[c, r].Value = _letters[r, c];

            dgvArray.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void NavigateTo(Form target)
        {
            target.StartPosition = FormStartPosition.CenterScreen;
            target.FormClosed += (s, _) => this.Close();
            target.Show();
            this.Hide();
        }

        private void btnNavPart1_Click(object sender, EventArgs e)
        {
            if (!(this is FormPart1))
                NavigateTo(new FormPart1());
        }

        private void btnNavPart2_Click(object sender, EventArgs e)
        {
        }

        private void btnNavPart3_Click(object sender, EventArgs e)
        {
            if (!(this is FormPart3))
                NavigateTo(new FormPart3());
        }
    }
}