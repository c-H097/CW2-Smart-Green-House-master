using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAgriTech
{
    public class HumidityActuator : Actuator
    {
        private double humidity;

        public double Humidity
        {
            get { return humidity; }
            set { humidity = value; }
        }



        public HumidityActuator(string nodeID, string sensorNodeID, double min, double max) : base(nodeID, sensorNodeID, min, max)
        {
            humidity = 0.0;
        }

        public override void Toggle(double currentValue)
        {
            //ensures humidity value is 0-100
            if (!(currentValue >= 0 && currentValue <= 100))
            {
                throw new ArgumentOutOfRangeException("Humidity value must be within the range of 0 to 100.");
            }

            humidity = currentValue;
           
            if (!IsRunning)   // if the actuator is not running/broken
            {
                Console.WriteLine("Humidity actuator is not running");
                return;
            }

            // Implement the logic to toggle the humidity actuator on or off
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
            Console.WriteLine("Humidity actuator is turned on");
        }

        public override void Off()
        {
            // changes isActive status and displays a message saying that is turned off
            IsActive = false;
            Console.WriteLine("Humidity actuator is turned off");
        }
    }
}
