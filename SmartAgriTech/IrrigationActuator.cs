using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAgriTech
{
    public class IrrigationActuator : Actuator
    {
        private double soilMoisture;

        public double SoilMoisture
        {
            get { return soilMoisture; }
            set { soilMoisture = value; }
        }


        //parameterized constructor
        public IrrigationActuator(string nodeID, string sensorNodeID, double min, double max) : base(nodeID, sensorNodeID, min, max)
        {
            soilMoisture = 0.0;  // Initialize soil moisture to a default value
        }


        public override void Toggle(double currentValue)
        {
            // ensures soil moisture value is a positive number
            if (currentValue < 0)
            {
                throw new ArgumentOutOfRangeException("Soil moisture value must be a positive number.");
            }


            soilMoisture = currentValue;

            if (!IsRunning)   // if the actuator is not running/broken
            {
                Console.WriteLine("Irrigation actuator is not running");
                return;
            }


            // Implement the logic to toggle the irrigation actuator on or off
            if (currentValue < Min && !IsActive)   // if under min and not already active, turn on
            {
                On();
            }
            else if (currentValue > Max && IsActive)  // if too high and already active, turn off
            {
                Off();
            }
        }


        public override void On()
        {
            // changes isActive status and displays a message saying that is turned on
            IsActive = true;
            Console.WriteLine("Irrigation actuator is turned on");
        }


        public override void Off()
        {
            // changes isActive status and displays a message saying that is turned off
            IsActive = false;
            Console.WriteLine("Irrigation actuator is turned off");
        }



    }
}
