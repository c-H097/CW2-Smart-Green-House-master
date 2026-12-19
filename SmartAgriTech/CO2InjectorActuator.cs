using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAgriTech
{
    public class CO2InjectorActuator : Actuator
    {
        private double co2Concentration;

        public double CO2Concentration
        {
            get { return co2Concentration; }
            set { co2Concentration = value; }
        }


     

        public CO2InjectorActuator(string nodeID, string sensorNodeID, double min, double max) : base(nodeID, sensorNodeID, min, max)
        {
            co2Concentration = 0.0;
        }


        public override void Toggle(double currentValue)
        {
            //ensures value is positive
            if (currentValue < 0)
            {
                throw new ArgumentOutOfRangeException("CO2 concentration value must be a positive number.");
            }

            co2Concentration = currentValue;

            if (!IsRunning)   // if the actuator is not running/broken
            {
                Console.WriteLine("CO2 Injector actuator is not running");
                return;
            }


            // Implement the logic to toggle the CO2 injector actuator on or off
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
            Console.WriteLine("CO2 Injector actuator is turned on");
        }


        public override void Off()
        {
            // changes isActive status and displays a message saying that is turned off
            IsActive = false;
            Console.WriteLine("CO2 Injector actuator is turned off");
        }
    }
}
