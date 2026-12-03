using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session01
{
    #region question1Practical

    
    public struct DeliveryAddress2
    {
      
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress2(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }
    #endregion
}
