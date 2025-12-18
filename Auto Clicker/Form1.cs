using System.Globalization;

namespace Auto_Clicker
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form_Load(object sender, EventArgs e)
        {
            TimerTextBox.Text = Vars.ClickInterval.ToString();
            UpdateText();
            this.ActiveControl = TimerLabel;
        }

        private void ChangeTimerValue(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TimerTextBox.Text))
            {
                return;
            }
            Vars.ClickInterval = Convert.ToInt32(TimerTextBox.Text);
        }

        private void TimerTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void UpdateText()
        {
            CultureInfo CultInfo = CultureInfo.InstalledUICulture;
            if(CultInfo.TwoLetterISOLanguageName == "pt")
            {
                labelDescription.Text = "Tempo entre os clicks em milisegundos.";
                KeyLabel.Text = "Botão: F8";
            }
        }
    }
}
