using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Assignment_02
{
    internal class Smart_Delivery
    {
        public struct DeliveryAddress
        {
            public string City;
            public string Street;
            public int BuildingNumber;

            public DeliveryAddress(string city, string street, int buildingNumber)
            {
                City = city;
                Street = street;
                BuildingNumber = buildingNumber;
            }

            public string GetFullAddress()
            {
                return BuildingNumber + " " + Street + ", " + City;
            }
        }
        public class Shipment
        {
            private string trackingCode;
            private string description;
            private double weight;
            private decimal deliveryFee;

            public DeliveryAddress Destination { get; set; }

            public string TrackingCode
            {
                get { return trackingCode; }
                private set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        trackingCode = value;
                }
            }

            public string Description
            {
                get { return description; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        description = value;
                }
            }

            public double Weight
            {
                get { return weight; }
                set
                {
                    if (value > 0)
                        weight = value;
                }
            }

            public decimal DeliveryFee
            {
                get { return deliveryFee; }
                private set
                {
                    if (value > 0)
                        deliveryFee = value;
                }
            }

            public virtual decimal EstimatedCost
            {
                get { return DeliveryFee + ((decimal)Weight * 5); }
            }

            // Constructor 1
            public Shipment(string trackingCode)
            {
                this.trackingCode =
                    string.IsNullOrWhiteSpace(trackingCode)
                    ? "Unknown" : trackingCode;

                description = "Unknown";
                weight = 1;
                deliveryFee = 50;

                Destination = new DeliveryAddress("Unknown", "Unknown", 0);
            }

            // Constructor 2
            public Shipment(
                string trackingCode,
                string description,
                double weight,
                decimal deliveryFee,
                DeliveryAddress destination)
            {
                this.trackingCode =
                    string.IsNullOrWhiteSpace(trackingCode)
                    ? "Unknown" : trackingCode;

                this.description =
                    string.IsNullOrWhiteSpace(description)
                    ? "Unknown" : description;

                this.weight = weight > 0 ? weight : 1;
                this.deliveryFee = deliveryFee > 0 ? deliveryFee : 50;

                Destination = destination;
            }

            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee > 0)
                    DeliveryFee = newFee;
            }

            public virtual void PrintShipment()
            {
                Console.WriteLine("Tracking Code: " + TrackingCode);
                Console.WriteLine("Description: " + Description);
                Console.WriteLine("Weight: " + Weight + " KG");
                Console.WriteLine("Delivery Fee: " + DeliveryFee + " EGP");
                Console.WriteLine("Destination: " + Destination.GetFullAddress());
                Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
            }
        }
    }
}
