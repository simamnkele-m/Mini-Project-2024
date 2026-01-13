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
    public partial class Booking : Form
    {
        public Booking()
        {
            InitializeComponent();
        }

        //declare constants
        const double ParkingRate = 150;
        const double HospServRate = 1500;
        const double GeneralRate = 1.1;
        const double BestStandsRate = 1.5;
        const double SuiteRate = 2500;

        //there are no global variables

        private void bookingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //declare and assign non-global variables
            double dblTicketCost = 0;
            double dblAddServiceCost = 0;
            int intNumPpl = (int)UpDwnNumPpl.Value;

            //declare array
            double[] NewLowestPrice = new double[3];
            cmbMatch.Items.Add(ArrayClass.LowestPrice);

            // Retrieved the price based on the selected match assigned to match
            double matchPrice = ArrayClass.LowestPrice[cmbMatch.SelectedIndex];


            //code to take items from array and place them into combo box
            int intMatchCount;
            for (intMatchCount = 0; intMatchCount < ArrayClass.Match.Length; ++intMatchCount)
            {
                cmbMatch.Items.Add(ArrayClass.Match[intMatchCount]);
            }

            //set minimum and maximum date to restrict user
            //the maximum date is used to validate the user's chosen date
            dateTimePicker1.MinDate = DateTime.Today;
            dateTimePicker1.MaxDate = DateTime.Today.AddDays(7);

            // Get the selected date from the DateTimePicker control
            DateTime selectedDate = dateTimePicker1.Value;

            // Format the selected date
            string formattedDate = selectedDate.ToString("dddd, dd MMMM yyyy");

            //assign booleans
            bool blnValidMatch = true;
            bool blnValidPeople = true;
            bool blnValidDate = true;
            bool blnValidSeat = true;
            bool blnValidAddOpt = true;

            //call methods that validate the input
            blnValidMatch = ValidateMatch(blnValidMatch, intMatchCount);
            blnValidPeople = ValidatePeople(blnValidPeople);
            blnValidDate = ValidateDate(blnValidDate);
            blnValidSeat = ValidateSeat(blnValidSeat);
            blnValidAddOpt = ValidateAddOpt(blnValidAddOpt);
           
            //Claculations if the Inputs are valid
            if (blnValidMatch == true &&
                blnValidPeople == true &&
                blnValidDate == true &&
                blnValidSeat == true &&
                blnValidAddOpt == true)
            {
                //call method calculating Ticket Cost
                dblTicketCost = CalcTicketCost(dblTicketCost, intNumPpl, matchPrice);

                //call mt=ethd calculating cost of Additional Services
                dblAddServiceCost = CalcAddServices(dblAddServiceCost, dblTicketCost, intNumPpl);

            }

            //calculate the total cost of the ticket
            dblTicketCost += dblAddServiceCost;

            //display output
            DisplayOutput(intNumPpl, dblTicketCost, formattedDate);
        }

        //method to validate Matches
        private bool ValidateMatch (bool blnValidMatch, int intMatchCount)
        {
          
            //validate matches
            if (intMatchCount <= 0)
            {
                MessageBox.Show("Please choose a valid Match","Invalid Match");
                blnValidMatch = false;
            }
            //return blnValidMatch
            return blnValidMatch;
        }

        //method to validate number of people
        private bool ValidatePeople (bool blnValidPeople)
        {
            //validate number of people
            if(UpDwnNumPpl.Value < 1) 
            {
                MessageBox.Show("Please choose valid number of people", "Invalid Number of People");
                blnValidPeople = false;
            }
            //return blnValidPeople
            return blnValidPeople;
        }
        
        //method to validate date
        private bool ValidateDate (bool blnValidDate) 
        {
            //validate date
            if (dateTimePicker1.Value > dateTimePicker1.MaxDate)
            {
                MessageBox.Show("Please choose a date within 7 days","Invalid Date");
                blnValidDate = false;
            }
            //return the blnValidDate
            return blnValidDate;
        }

        //method to validate user's seat
        private bool ValidateSeat (bool blnValidSeat)
        {
            //validate seat
            if (!radBehindStmp.Checked &&
                !radBestStands.Checked &&
                !radGeneral.Checked &&
                !radSuite.Checked)
            {
                MessageBox.Show("Please choose a Seat", "Invalid Seat");
                blnValidSeat = false;
            }
            //return blnValidSeat
            return blnValidSeat;
        }

        //method to validate additional options
        private bool ValidateAddOpt (bool blnValidAddOpt) 
        {
            //validate the Additional options
            if (!chckHospServ.Checked && !chckPark.Checked)
            {
                MessageBox.Show("Please choose one of the additional options", "Invalid option");
                blnValidAddOpt = false;
            }

            //return booolean for Additional Options
            return blnValidAddOpt;
        }

        //method to calculate the cost of tickets
        private double CalcTicketCost (double dblTicketCost, int intNumPpl, double matchPrice)
        {
            if (radBestStands.Checked)
            { dblTicketCost = intNumPpl * BestStandsRate * matchPrice; }
            else

            if (radBehindStmp.Checked)
            { dblTicketCost = intNumPpl * matchPrice; }
            else

            if (radGeneral.Checked)
            { dblTicketCost = intNumPpl * GeneralRate * matchPrice; }
            else

            if (radSuite.Checked)
            { dblTicketCost = intNumPpl * SuiteRate * matchPrice; }


            return dblTicketCost;
        }

        //method to calcuate the cost of additional services
        private double CalcAddServices (double dblAddServiceCost, double dblTicketCost, int intNumPpl)
        {
            if (chckHospServ.Checked)
            { dblAddServiceCost = HospServRate * intNumPpl; }
            else
                if (chckPark.Checked)
                { dblAddServiceCost = ParkingRate; }

            return dblAddServiceCost;
        }

        //method to dissplay output
        private void DisplayOutput (int intNumPpl, double dblTicketCost, string formattedDate)
        {
            lblNumTickets.Text = intNumPpl.ToString("C2");
            lblTotCost.Text = dblTicketCost.ToString("C2");
            lblDate.Text = formattedDate;
            lblMatchName.Text = cmbMatch.Items[cmbMatch.SelectedIndex].ToString();

        }

        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //clear the form
            lblNumTickets.Text = string.Empty;
            lblTotCost.Text = string.Empty;
            lblDate.Text = string.Empty;
            lblMatchName.Text = string.Empty;
            radBehindStmp.Checked = false;
            radBestStands.Checked = false;
            radGeneral.Checked = false;
            radSuite.Checked = false;
            dateTimePicker1.Value = DateTime.Today;
            UpDwnNumPpl.Value = 0;
            chckHospServ.Checked = false;
            chckPark.Checked = false;
            cmbMatch.SelectedIndex = 0;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Login f2 = new Login();
            //make admin form invisible
            this.Visible = false;
            //show new instance of Login form
            f2.ShowDialog();
        }
    }
}
