using SmartAgriTech;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAgriTech
{


    public class LightActuator : Actuator
    {
        private double lightIntensity;

        public double LightIntensity
        {
            get { return lightIntensity; }
            set { lightIntensity = value; }
        }



  

        //constructor method with parameters, removed IsActive and IsRunning
        public LightActuator(string nodeID, string sensorNodeID, double min, double max) : base(nodeID, sensorNodeID, min, max)
        {
            lightIntensity = 0.0;
        
        }


        public override void Toggle(double currentValue)
        {
            //ensures light intensity value is positive
            if (currentValue < 0)
            {
                throw new ArgumentOutOfRangeException("Light intensity value must be a positive number.");
            }

            lightIntensity = currentValue;

            if (!IsRunning)   // if the actuator is not running/broken
            {
                Console.WriteLine("Light actuator is not running");
                return;
            }

            // Implement the logic to toggle the light actuator on or off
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
            Console.WriteLine("Light actuator is turned on");
        }

        public override void Off()
        {
            // changes isActive status and displays a message saying that is turned off
            IsActive = false;
            Console.WriteLine("Light actuator is turned off");
        }





    }
}
