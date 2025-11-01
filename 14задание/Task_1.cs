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

    public partial class Task_1 : Form
    {
        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (m.Msg == 16)
            {
                Form1.OnCloseEventFn(this.Name);
            }
        }

        public Task_1()
        {
            InitializeComponent();

        }

        private void doneButton_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Your agent: Sam Smith 345-765-43");
            showEvents.CallEvent("Wanted to see contacts for 1 task");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Password from the President's office: 789.44.78");
            showEvents.CallEvent("Wanted to see data for task 1");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Cabinet cabinetform = new Cabinet();
            cabinetform.Show();
            showEvents.CallEvent("You came back");
        }
    }
}
