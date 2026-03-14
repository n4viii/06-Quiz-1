using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WindowsFormsAppArrays
{
    public static class TextBoxExtensions
    {
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);

        public static void SetCueBanner(this TextBox textBox, string placeholder, bool hideOnFocus = true)
        {
            SendMessage(textBox.Handle, EM_SETCUEBANNER, hideOnFocus ? 1 : 0, placeholder);
        }
    }

    public partial class FormPart3 : Form
    {
        public FormPart3()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;

            btnNavPart3.Enabled = false;

            txtMessage.SetCueBanner("Type your message here...", hideOnFocus: true);
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            var message = txtMessage.Text ?? string.Empty;
            bool containsHello = message.IndexOf("hello", StringComparison.OrdinalIgnoreCase) >= 0;

            lblResult.Text = containsHello
                ? "✅ The message contains \"hello\"."
                : "❌ The message does NOT contain \"hello\".";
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
            if (!(this is FormPart2))
                NavigateTo(new FormPart2());
        }

        private void btnNavPart3_Click(object sender, EventArgs e)
        {
        }
    }
}