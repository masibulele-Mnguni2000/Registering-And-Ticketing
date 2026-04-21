using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Registering_And_Ticketing
{
    public partial class Form1 : Form
    {
        List<ViewEvents> viewEventsL = new List<ViewEvents>();
        RegisterAttendee currentAttendee; 
        BookEvent currentBooking;
        public Form1()
        {
            InitializeComponent();

            pnlViewEvents.Visible = false;
            pnlRegister.Visible = false;
            pnlBookTickets.Visible = false;
            

            ViewEvents viewEvents = new ViewEvents(" Freshers Cup","22 April 2026",200);
            ViewEvents viewEvents1 = new ViewEvents("Winter Dance","30 April 2026",300);
            ViewEvents viewEvents2 = new ViewEvents("Gas Motorsport", "19 June 2026", 1500);
            
            //viewEventsL=new List<ViewEvents>() ;
            viewEventsL.Add(viewEvents);
            viewEventsL.Add(viewEvents1);
            viewEventsL.Add(viewEvents2);

            dgvEvents.DataSource = viewEventsL;
            
            cmbSelectEvent.DataSource = viewEventsL;
            cmbSelectEvent.DisplayMember = "Name";
            cmbSelectEvent.ValueMember = "Name";
        }
        public void Event()
        {

        }

        private void pnlTicket_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnlViewEvents.Visible = true;
        }

        private void btnCloseEvents_Click(object sender, EventArgs e)
        {
            pnlViewEvents.Visible=false;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCreateEvent_Click(object sender, EventArgs e)
        {
            try
            {
                ViewEvents viewEvents3 = new ViewEvents(txtAddName.Text, txtAddDate.Text, double.Parse(txtEnterPrice.Text));

                viewEventsL.Add(viewEvents3);
                dgvEvents.DataSource = null;
                dgvEvents.DataSource = viewEventsL;

                cmbSelectEvent.DataSource = null;
                cmbSelectEvent.DataSource = viewEventsL;
                cmbSelectEvent.DisplayMember = "Name";
                //cmbSelectEvent.ValueMember = "Name";
            }
            catch (FormatException)
            {
                MessageBox.Show("Please validate your entries.");
            }


        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtAddDate.Clear();
            txtAddName.Clear();
            txtEnterPrice.Clear();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            pnlRegister.Visible = true;
        }

        public void cmbSelectEvent_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnCloseEvents2_Click(object sender, EventArgs e)
        {
            pnlRegister.Visible=false;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                currentAttendee = new RegisterAttendee(txtEnterName.Text, txtEmail.Text, txtPhoneNumber.Text, int.Parse(txtAge.Text), cmbSelectEvent.Text);
                MessageBox.Show($"Registration successfull.\n\n" +
                                $"Name : {currentAttendee.AttendeeName}\n\n"+
                                $"Email : {currentAttendee.AttendeeEmail}\n\n"+
                                $"Phone Numer : {currentAttendee.AttendeePhoneNumber}\n\n"+
                                $"Age : {currentAttendee.Age}\n\n");
                               
            }
            catch (FormatException)
            {
                MessageBox.Show("Please validate your entries.");
            }
            
                              
            
        }

        private void btnClose3_Click(object sender, EventArgs e)
        {
            pnlBookTickets.Visible=false;
        }

        private void btnBookTickets_Click(object sender, EventArgs e)
        {
            pnlBookTickets.Visible = true;
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            try
            {
                currentBooking = new BookEvent(cmbSelectEvent.Text, int.Parse(txtNumTickets.Text));
                ViewEvents selectedEvent = (ViewEvents)cmbSelectEvent.SelectedItem;//creates object from VewEvents Class
                int numTickets = int.Parse(txtNumTickets.Text);
                double totalCost = selectedEvent.Price * numTickets;
                MessageBox.Show($"Ticket/s reserved.\n\n" +
                                $"Number of tickets : {numTickets}\n\n" +
                                $"Total cost : {totalCost:C}");
            }
            catch (FormatException) { MessageBox.Show("PLease validate your entries."); }
                
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (currentBooking==null)
            {
                MessageBox.Show("Please book tickets first.");
                return;
            }
            if (currentAttendee==null)
            {
                MessageBox.Show("Please register first.");
                return;
            }
            ViewEvents selectedEvent = (ViewEvents)cmbSelectEvent.SelectedItem;//creates object from VewEvents Class
            int numTickets = int.Parse(txtNumTickets.Text);
            double totalCost = selectedEvent.Price * numTickets;
            Guid ticketID = Guid.NewGuid();
            MessageBox.Show($"TICKET ID: {ticketID}\n\n" +
                            "Attendee\n" +
                            $"Full Name : {currentAttendee.AttendeeName}\n" +
                            $"Email     : {currentAttendee.AttendeeEmail}\n" +
                            $"Phone     : {currentAttendee.AttendeePhoneNumber}\n" +
                            $"Age       : {currentAttendee.Age}\n" +
                            "Event\n" +
                            $"Event name  : {selectedEvent.Name}\n" +
                            $"Event date  : {selectedEvent.Date}\n" +
                            $"Event price : {selectedEvent.Price:C}\n" +
                            "Booking" +
                            $"Tickets    : {currentBooking.NumTickets}\n" +
                            $"Total cost : {totalCost:C}\n");



        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            if (dgvEvents.SelectedRows.Count==0)
            {
                MessageBox.Show("Please select a row.");
                return;
            }
            
            ViewEvents selectedRow = (ViewEvents)dgvEvents.SelectedRows[0].DataBoundItem;
            viewEventsL.Remove(selectedRow);

            dgvEvents.DataSource = null;
            dgvEvents.DataSource = viewEventsL;

            cmbSelectEvent.DataSource = null;
            cmbSelectEvent.DataSource = viewEventsL;
            cmbSelectEvent.DisplayMember = "Name";
            cmbSelectEvent.ValueMember = "Name";


        }
    }
}
