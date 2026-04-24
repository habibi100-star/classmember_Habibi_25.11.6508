using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace classmember_6508
{
    public class PlaneTicket
    {
        // field
        private string _origin;
        private string _destination;
        private int _cost;
        private string _currency;

        // property 
        public string Origin
        {
            get { return _origin; }
            set { _origin = value; }
        }
        public string Destination
        {
            get { return _destination; }
            set { _destination = value; }
        }
        public int Cost
        {
            get { return _cost; }
            set { _cost = value; }
        }
        public string Currency
        {
            get { return _currency; }
            set { _currency = value; }
        }
    }
}

