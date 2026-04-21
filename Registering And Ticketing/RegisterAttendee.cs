using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Registering_And_Ticketing
{
    public class RegisterAttendee
    {
        public string AttendeeName { get; set; }
        public string AttendeeEmail { get; set; }
        public string AttendeePhoneNumber { get; set; }
        public int Age { get; set; }
        public string SelectedEvent { get; set; }

        public RegisterAttendee(string name ,string email, string phoneNumber, int age, string selectedEvent )//Constructor
        {
            AttendeeName = name;
            AttendeeEmail = email;
            AttendeePhoneNumber = phoneNumber;
            Age = age;
            SelectedEvent = selectedEvent;

        }
    }
}
