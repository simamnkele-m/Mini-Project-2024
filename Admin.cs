using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mini_Project_2699902
{
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
        }

        public static string InputBox(string prompt, string title, string defaultValue)
        {
            InputBoxDialog ib = new InputBoxDialog();
            ib.FormPrompt = prompt;
            ib.FormCaption = title;
            ib.DefaultValue = defaultValue;
            ib.ShowDialog();
            string s = ib.InputResponse;
            ib.Close();
            return s;
        }


        private void btnReturn_Click(object sender, EventArgs e)
        {
            //declare a new instance of the Login form
            Login f2 = new Login();
            //make admin form invisible
            this.Visible = false;
            //show new instance of Login form
            f2.ShowDialog();
        }

        private void btnAddMathes_Click(object sender, EventArgs e)
        {
            //declare the array
            string[] NewMatch = new string[3];
            double[] NewLowestPrice = new double[3];

            //declare non-global variables

            //FOR Loop initialisation, termination, alteration
            for ( int intLoopCount = 0; intLoopCount < 3; intLoopCount++ )
            {
                //input box for the Prices              
                NewLowestPrice[intLoopCount] = Convert.ToDouble(InputBox("Please enter the prices", "ARRAY INPUT", ""));

                //input box for the Matches
                NewMatch[intLoopCount] = InputBox("Please input the Matches", "MATCHES INPUT", "");

                
            }

            ArrayClass.Match = NewMatch;
            ArrayClass.LowestPrice = NewLowestPrice;

        }

    }
}
