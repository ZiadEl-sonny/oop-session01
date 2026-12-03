using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session01
{
    //1.All fields are public any one can access it
    //2.Values can be invalid
    //3.The struct cannot enforce rules or keep fields consistent when values change
    
    //internal struct Shipment
    //{

    //    public string description;
    //    public double weight;
    //    public decimal deliveryFee;
    //}
    internal struct Shipment
    {


            private string _description;
            private double _weight;
            private decimal _deliveryFee;

            public string Description
            {
                get => _description;
                set => _description = value;
            }

            public double Weight
            {
                get => _weight;
                set
                {
                if (value < 0)
                { throw new ArgumentOutOfRangeException(nameof(value)); }
                _weight = value;

            }
            }

            public decimal DeliveryFee
            {
                get => _deliveryFee;
                set
                {
                    if (value < 0)
                        throw new ArgumentOutOfRangeException(nameof(value));
                    _deliveryFee = value;
                }
            }
        


    }
}
