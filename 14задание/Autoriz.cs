using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _14задание
{
    public partial class Autoriz : Form
    {
        // Вызов ивента через OnCloseEventFn
        protected override void WndProc( ref Message m ) {
            base.WndProc( ref m );

            if ( m.Msg == 16 ) {
                Form1.OnCloseEventFn( this.Name );
            }
        }

        public Autoriz()
        {
            InitializeComponent();

            this.passField.AutoSize = false;
            this.passField.Size = new Size(this.passField.Size.Width, 43);

            loginField.Text = "Your login";
            loginField.ForeColor = Color.Gray;

            passField.Text = "Your password";
            passField.ForeColor = Color.Gray;
        }

        private void loginField_Enter(object sender, EventArgs e)
        {
            if (loginField.Text == "Your login")
            {
                loginField.Text = "";
                loginField.ForeColor = Color.Black;
            }
        }

        private void loginField_Leave(object sender, EventArgs e)
        {
            if (loginField.Text == "")
            {
                loginField.Text = "Your login";
                loginField.ForeColor = Color.Gray;
            }
        }

        private void passField_Enter(object sender, EventArgs e)
        {
            if (passField.Text == "Your password")
            {
                passField.Text = "";
                passField.ForeColor = Color.Black;
            }
        }

        private void passField_Leave(object sender, EventArgs e)
        {
            if (loginField.Text == "")
            {
                loginField.Text = "Your password";
                loginField.ForeColor = Color.Gray;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String loginUser = loginField.Text;
            String passUser = passField.Text;

            DB db = new DB();
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            MySqlCommand command = new MySqlCommand("SELECT * FROM `users`  WHERE `login` = @uL AND `pass` = @uP ", db.getConnection());

            command.Parameters.Add("@uL", MySqlDbType.VarChar).Value = loginUser;
            command.Parameters.Add("@uP", MySqlDbType.VarChar).Value = passUser;

            adapter.SelectCommand = command;
            adapter.Fill(table);

            if (table.Rows.Count > 0)
            {
                this.Hide();
                Cabinet cabinetform = new Cabinet();
                cabinetform.Show();

            }

            else
                MessageBox.Show("We do not have you in base.");
            // Вызов собития через класс, запись ("")
            // Кликаю на кнопку - вызывается функция
            showEvents.CallEvent("Started to work on your page");
        }

        private void label3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Secret secretform = new Secret();
            secretform.Show();
            
        }

        private void label1_Click( object sender, EventArgs e ) {

        }
    }
}
