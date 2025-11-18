using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SQLServerCodeFirstApproach
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(Object  sender, EventArgs e )
        {
            InsertPassengerDetails();
            UpdatePassengerDetails();
            GetAllPassengerDetails();
            DeletePassengerDetails();
        }

        public void InsertPassengerDetails()
        {
            var PassengerInfo = new PassengerDetails // constructor call
            {
                PASSENGER_NAME = "SAKTHI",
                PASSENGER_NUMBER = 25,
                ADDRESS = "Tirupur",
                CONTACT = "94371367891"
            };
            using (var Context = new FlightDetails())
            {
                Context.PassengerDetails.Add(PassengerInfo);
                Context.SaveChanges();
            }
        }

        public void UpdatePassengerDetails()
        {
            using (var Context = new FlightDetails())
            {
                PassengerDetails ExistingPassenger = Context.PassengerDetails.Where(a => a.PASSENGER_NUMBER == 22).FirstOrDefault();
                ExistingPassenger.ADDRESS = "CBE";
                Context.SaveChanges();

            }
        }

        public void DeletePassengerDetails()
        {
            using (var Context = new FlightDetails())
            {
                PassengerDetails ExistingPassenger = Context.PassengerDetails.Where(a => a.PASSENGER_NUMBER == 22).FirstOrDefault();
                Context.PassengerDetails.Remove(ExistingPassenger);
                Context.SaveChanges();

            }
        }

        public void GetAllPassengerDetails()
        {
            List<PassengerDetails> AllPassenger = new List<PassengerDetails>();
            using (var Context = new FlightDetails())
            {
                AllPassenger = Context.PassengerDetails.OrderBy(a => a.PASSENGER_NAME).ToList();

            }
        }


    }
}
