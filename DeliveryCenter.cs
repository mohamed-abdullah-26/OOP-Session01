using System;

public struct DeliveryCenter
{
  
        private Shipment[] shipments;
        private int count;

        private void EnsureInitialized()
        {
            if (shipments == null)
            {
                shipments = new Shipment[10];
                count = 0;
            }
        }

        public Shipment this[int index]
        {
            get
            {
                EnsureInitialized();
                if (index >= 0 && index < count)
                {
                    return shipments[index];
                }
                return default;
            }
            set
            {
                EnsureInitialized();
                if (index >= 0 && index < count)
                {
                    shipments[index] = value;
                }
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                EnsureInitialized();
                if (string.IsNullOrWhiteSpace(trackingCode))
                {
                    return default;
                }

                for (int i = 0; i < count; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }
                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            EnsureInitialized();

            if (count >= shipments.Length)
            {
                return false;
            }

            shipments[count] = shipment;
            count++;
            return true;
        }
    }











	
