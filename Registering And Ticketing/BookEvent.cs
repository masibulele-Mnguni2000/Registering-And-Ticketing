using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Registering_And_Ticketing
{
    public class BookEvent
    {
        public string SelectedEvent { get; set; }
        public int NumTickets { get; set; }


        public BookEvent(string selectedEvent, int numTickets)
        {
            SelectedEvent = selectedEvent;
            NumTickets = numTickets;

        }

    }
}
