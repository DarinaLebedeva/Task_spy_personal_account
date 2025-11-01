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
    public partial class Task_2 : Form
    {
        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (m.Msg == 16)
            {
                Form1.OnCloseEventFn(this.Name);
            }
        }
        public Task_2()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Cabinet cabinetform = new Cabinet();
            cabinetform.Show();
            showEvents.CallEvent("You wanted to go back");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sam Smith will be with you as a lawyer (835-27-007).");
            showEvents.CallEvent("Wanted to see contacts");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Before start the speach do not look at the Russian side. They will know everything immideately. They are too smart.");
            showEvents.CallEvent("Wanted to see data");
        }
    }
}
