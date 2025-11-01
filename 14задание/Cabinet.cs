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
    public partial class Cabinet : Form
    {
        /* Событие для изменения цвета кнопки. И тип события:
        обработчики этого события - методы, принимающие один аргумент типа */
        private event Action<System.Windows.Forms.Button> OnChangeColorButton = delegate { };

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (m.Msg == 16)
            {
                Form1.OnCloseEventFn(this.Name);
            }
        }
        public Cabinet()
        {
            InitializeComponent();

            OnChangeColorButton += (System.Windows.Forms.Button pButton) =>
            {
                // Вызов метода CallEvent объекта showEvents с аргументом ChangeColorButtonClicked.
                showEvents.CallEvent("ChangeColorButtonClicked");
                // Установка цвета кнопки на зеленый.
                pButton.ForeColor = Color.Green;

            };
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Task_2 taskform = new Task_2();
            taskform.Show();
        }

        private void doneButton_Click(object sender, EventArgs e) // Источник события.
        {
            // Вызов события для кнопки первого задания.
            OnChangeColorButton.Invoke(Task_1Button);

        }

        private void doneButton2_Click(object sender, EventArgs e) // Источник события.
        {
            // Вызов события для кнопки второго задания.
            OnChangeColorButton.Invoke(Task_2Button);
            //Task_2Button.ForeColor = Color.Green;
        }

        private void Task_1Button_Click(object sender, EventArgs e)
        {
            this.Hide();
            Task_1 taskform = new Task_1();
            taskform.Show();
        }

        private void Cabinet_Load(object sender, EventArgs e)
        {

        }

        private void leaveButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            Autoriz autorizform = new Autoriz();
            autorizform.Show();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Button buttonform = new Button();
            buttonform.Show();
        }
    }
}
