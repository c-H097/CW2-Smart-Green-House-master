using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAgriTech
{
    public class TempActuator : Actuator
    {
        private double airTemp;


        public double AirTemp
        {
            get { return airTemp; }
            set { airTemp = value; }
        }



        public TempActuator(string nodeID, string sensorNodeID, double min, double max) : base(nodeID, sensorNodeID, min, max)
        {
            airTemp = 0.0;
        }


        public override void Toggle(double currentValue)
        {
            // ensures temperature value is a positive number
            if (currentValue < 0)
            {
                throw new ArgumentOutOfRangeException("Temperature value must be a positive number.");
            }

            if (!IsRunning)   // if the actuator is not running/broken
            {
                Console.WriteLine("Temperature actuator is not running");
                return;
            }


            airTemp = currentValue;

            // Implement the logic to to activate cooler or heater based on currentValue and the Min and Max thresholds
            if (currentValue < Min && !IsActive)   //  if value is below the min, and already not active, heater method is called 
            {
                Heater();
            }
            else if (currentValue > Max && !IsActive)   // if value is above max, cooler method is called
            {
                Cooler();
            }
            else if (currentValue >= Min && currentValue <= Max && IsActive)   // if value is within range, the actuator is turned off
            {
                Off();
            }

        }

        // private, only accessed inside this class, controlled by Toggle()
        private void Heater()
        {
            // logic to turn on the heater
            On();
            Console.WriteLine("Heater is turned on");
        }


        private void Cooler()
        {
            // logic to turn on the cooler
            On();
            Console.WriteLine("Cooler is turned on");
        }




        public override void On()
        {
            // changes isActive status to true
            IsActive = true;
        }

        public override void Off()
        {
            // changes isActive status to false and displays a message saying that is turned off
            IsActive = false;
            Console.WriteLine("Temperature actuator is turned off");
        }
    }
}
