using System;
using RouteOOP3.Structs;
using RouteOOP3.Interfaces;

namespace RouteOOP3.Classes
{
    public abstract class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;


        // Destination property
        // public read and write

        public DeliveryAddress Destination { get; set; }


        // TrackingCode
        // read only from outside

        public string TrackingCode
        {
            get { return trackingCode; }
        }


        // Description
        // read and write validation

        public string Description
        {
            get { return description; }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }


        // Weight read and write and greater than 0

        public decimal Weight
        {
            get { return weight; }

            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }


        // DeliveryFee
        // public getter and private setter  greater than 0

        public decimal DeliveryFee
        {
            get { return deliveryFee; }

            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }


        // EstimatedCost Every shipment calculate it owns cost


        public abstract decimal EstimatedCost
        {
            get;

        }


        // Constructor 1

        public Shipment(string trackingCode)
        {
            this.trackingCode = "Unknown";
            description = "Unknown";
            weight = 1;
            deliveryFee = 50;

            Destination = new DeliveryAddress(
                "Unknown",
                "Unknown",
                1
            );


            // validate tracking code

            if (!string.IsNullOrWhiteSpace(trackingCode))
            {
                this.trackingCode = trackingCode;
            }
        }


        // Constructor 2

        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            this.trackingCode = "Unknown";
            this.description = "Unknown";
            this.weight = 1;
            this.deliveryFee = 50;

            Destination = destination;


            // validate tracking code

            if (!string.IsNullOrWhiteSpace(trackingCode))
            {
                this.trackingCode = trackingCode;
            }


            // validate description

            if (!string.IsNullOrWhiteSpace(description))
            {
                this.description = description;
            }


            // validate weight

            if (weight > 0)
            {
                this.weight = weight;
            }


            // validate delivery fee

            if (deliveryFee > 0)
            {
                this.deliveryFee = deliveryFee;
            }
        }




        //    *******************************************
        //         Update weight method overloading 

        //    *******************************************


        // version  update weight directly

        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
            {
                Weight = newWeight;
            }
        }
        // version 2  update weight after adding extra packing weight

        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            decimal totalWeight = newWeight + packingWeight;

            if (totalWeight > 0)
            {
                Weight = totalWeight;
            }
        }


        // Update Delivery Fee

        public void UpdateDeliveryFee(decimal newDeliveryFee)
        {
            if (newDeliveryFee > 0)
            {
                deliveryFee = newDeliveryFee;
            }
        }





        // Print Shipment we use abstract for every shipment that has own info

        public abstract void PrintShipment();
        

    }
}