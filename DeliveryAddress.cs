using System;

public struct DeliveryAddress
{
        public string city;
        public string street;
        public int buildingNumber;
        public DeliveryAddress(string c, string s, int b)
        {
            city = c;
            street = s;
            buildingNumber = b;
        }
        public string GetFullAddress()
        {
            return $"{buildingNumber} {street}, {city}";
        }
	}

