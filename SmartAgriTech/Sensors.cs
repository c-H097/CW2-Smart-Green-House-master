using SmartAgriTech;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography.X509Certificates;

namespace SmartAgriTech
{
    public abstract class Sensor
    {
        private readonly string nodeID;
        private readonly double currentValue;
        private int readingCount;
        private double totalValues;

        public string NodeID { get; set; }
        public double CurrentValue { get; set; } //not required --> maybe user wants to see average, not input a reading

        public Sensor(string nodeID)
        {

            {
                if (!string.IsNullOrWhiteSpace(nodeID)) //validation for a null entry --> " " / ""
                {
                    NodeID = nodeID;
                }
                else
                {
                    Console.WriteLine("NodeID can not be NULL");
                }
            }
        }

        public void ReadTelemetry()
        {
            Console.WriteLine("Reading generic telemetry..."); //general popup message --> visibility of system status
        }

        public void ReadTelemetry(double reading)
        {
            if (!(reading >= 0 && reading <= 10000))
            {
                throw new ArgumentOutOfRangeException(nameof(reading), "Reading must be between 0 and 10000.");
            }

            CurrentValue = reading;
            totalValues += reading;
            readingCount++;
        }

        public double CalculateAverage()
        {
            if (readingCount == 0) return 0; //avoids dividing by zero

            return totalValues / readingCount; //sum of values / amount of values
        }

        public void ResetValues()
        {
            totalValues = 0; //reset sum of values
            readingCount = 0; //reset reading count
        }
        public class CO2ConcentrationSensor : Sensor
        {


            public CO2ConcentrationSensor(string nodeID = "CO2ConcSensor_Zone1") : base(nodeID)
            {

                Console.WriteLine($"CO2Concentration: {CurrentValue} ppm"); //parts per million
            }
        }

        public class TemperatureSensor : Sensor
        {


            public TemperatureSensor(string nodeID = "TempSensor_Zone2") : base(nodeID)
            {
                Console.WriteLine($"Temperature: {CurrentValue} °C"); //celsius
            }

        }

        public class SoilMoistureSensor : Sensor
        {

            public SoilMoistureSensor(string nodeID = "SoilMoistSensor_Zone3") : base(nodeID)
            {
                Console.WriteLine($"Soil Moisture: {CurrentValue} vwc"); //volumetric water content

            }

        }

        public class LightSensor : Sensor
        {

            public LightSensor(string nodeID = "LightSensor_Zone4") : base(nodeID)
            {
                Console.WriteLine($"Light Intensity: {CurrentValue} ppfd"); //photosynthetic photon flux density
            }

        }
        public class HumiditySensor : Sensor
        {

            public HumiditySensor(string nodeID = "HumiditySensor_Zone5") : base(nodeID)
            {
                Console.WriteLine($"Humidity: {CurrentValue} rh"); //relative humidity
            }

        }

    }
}