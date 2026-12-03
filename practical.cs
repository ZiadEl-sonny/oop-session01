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

    #region question2_3_4Practical
    public class Shipment2
    {

        private string _description;
        private double _weight;

        // Properties

        public string TrackingCode { get; private set; }

        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }

        public double Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }

        public decimal DeliveryFee { get; private set; }

        public DeliveryAddress Destination { get; set; }

        // Calculated Property

        public decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + ((decimal)Weight * 5m);
            }
        }

        // Constructor Overloading

        public Shipment2(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50m, default)
        {
        }

        public Shipment2(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Invalid Tracking Code");

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Invalid Description");

            if (weight <= 0)
                throw new ArgumentOutOfRangeException(nameof(weight));

            if (deliveryFee <= 0)
                throw new ArgumentOutOfRangeException(nameof(deliveryFee));

            TrackingCode = trackingCode;
            _description = description;
            _weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        // Methods

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public void PrintShipment()
        {
            Console.WriteLine($"TrackingCode: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"DeliveryFee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
    #endregion
}
