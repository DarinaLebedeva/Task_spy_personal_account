using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _14задание
{
    public partial class Secret : Form
    {
        // Событие, вызываемое при выходе на главную страницу.
        private event Action OnGotInButton = delegate { };


        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (m.Msg == 16)
            {
                Form1.OnCloseEventFn(this.Name);
            }
        }

        /* При возникновении события OnGotInButton будет вызван метод, который вызовет
         метод CallEvent объекта showEvents с аргументом GotButtonClicked. */
        public Secret()
        {
            InitializeComponent();

            OnGotInButton += () =>
            {
                showEvents.CallEvent( "GotButtonClicked");
            };
        }

        private void gotItButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            Autoriz autorizform = new Autoriz();

            // Вызывается событие OnGotInButton.
            OnGotInButton.Invoke();

            autorizform.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
