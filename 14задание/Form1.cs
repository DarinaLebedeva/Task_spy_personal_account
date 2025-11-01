using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _14задание {
    public partial class Form1 : Form {

        // Объявление публичного статического события.
        public static event Action OnCloseEvent;

        public Form1( ) {
            InitializeComponent( );

            OnCloseEvent += ( ) => {
                this.Close( );
            };
        }

        private void startButton_Click( object sender, EventArgs e ) {
            this.Hide( );
            Autoriz autorizform = new Autoriz( );
            autorizform.Show( );
            // Оповещение showEvents о событии.
            showEvents.CallEvent("You entered to the site");
        }

        public static void OnCloseEventFn( string szFrom ) {
            showEvents.CallEvent( "Action: OnProgramExit | From: " + szFrom );
            Form1.OnCloseEvent.Invoke( );
        }
    }
}
