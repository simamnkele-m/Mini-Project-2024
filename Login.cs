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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        int intInvAttempts = 0;
        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //declare non-global variables
            
            bool blnValidPassword = true;

            //call the method for the blnValidPassword
            blnValidPassword = ValidatePassword(blnValidPassword);
            if (intInvAttempts == 3)
            {
                MessageBox.Show("3 Attempts Reached", "Password Error");
                this.Close();
            }
            else
                if (blnValidPassword == true)
                {
                    if (txtPassword.Text == "LoginAdmin")
                    {
                        // declares a new instance of the Admin form (which, by default, is not visible)
                        Admin f1 = new Admin();
                        // makes the current form “invisible”
                        this.Visible = false;
                        // shows the new instance of the Admin form
                        f1.ShowDialog();
                    }
                    else

                        if (txtPassword.Text == "LoginFan")
                    {
                        // declares a new instance of the booking form (which, by default, is not visible)
                        Booking f1 = new Booking();
                        // makes the current form “invisible”
                        this.Visible = false;
                        // shows the new instance of the booking form
                        f1.ShowDialog();
                    }
                
    
                   
                }
           
             
        }

        //method for validating the password
        private bool ValidatePassword (bool blnValidPassword)
        { 
            if (txtPassword.Text != "LoginAdmin" 
                && txtPassword.Text != "LoginFan")
            {
                MessageBox.Show("Invalid Password", "Password error");
                blnValidPassword = false;
                intInvAttempts = intInvAttempts + 1;
            }

            return blnValidPassword;
        }

        private void clearToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            comboBoxLoginID.Items.Clear();
            txtPassword.Text = string.Empty;
        }

        private void exitToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }

    
}
