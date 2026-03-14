using System;
using System.Windows.Forms;

namespace WindowsFormsAppArrays
{
    public partial class FormPart1 : Form
    {
        private readonly string[] _classmates = new[]
        {
            "Harvey", "Ariel", "Christian", "Rafael", "Jericho", "Lamar"
        };

        public FormPart1()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;

            btnNavPart1.Enabled = false;
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            lstNames.Items.Clear();
            foreach (var name in _classmates)
            {
                lstNames.Items.Add(name);
            }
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
        }

        private void btnNavPart2_Click(object sender, EventArgs e)
        {
            if (!(this is FormPart2))
                NavigateTo(new FormPart2());
        }

        private void btnNavPart3_Click(object sender, EventArgs e)
        {
            if (!(this is FormPart3))
                NavigateTo(new FormPart3());
        }
    }
}