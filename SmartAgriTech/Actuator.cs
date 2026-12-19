using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAgriTech

{

    public abstract class Actuator
    {
        // private fields
        private string nodeID;
        private bool isActive;    // if its currently turned on and doing something, e.g. watering the plants, heating the greenhouse, etc.
        private bool isRunning;   // if its actively working and reading the sensor data, but not activated, and not broken or disabled
        private string sensorNodeID;
        private double min;
        private double max;

        //properties

        public string NodeID
        {
            get { return nodeID; }
            set 
            {
                // validation to ensure that the nodeID is not null or whitespace everytime value is assignm
                if (string.IsNullOrWhiteSpace(value))  // value referes to the value being assigned to the property
                {
                    throw new ArgumentException("NodeID cannot be empty.");
                }
                nodeID = value; }
        }

        public bool IsActive
        {
            get { return isActive; }
            set { isActive = value; }
        }

        public bool IsRunning
        {
            get { return isRunning; }
            set { isRunning = value; }
        }

        public string SensorNodeID
        {
            get { return sensorNodeID; }
            set 
            {
                // validation to ensure that the nodeID is not null or whitespace everytime value is assigned
                if (string.IsNullOrWhiteSpace(value))  // value referes to the value being assigned to the property
                {
                    throw new ArgumentException("sensorNodeID cannot be empty.");
                }
                sensorNodeID = value; }
        }

        public double Min
        {
            get { return min; }
            set {
                // validation to ensure min is a postiive number
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException("Min value must be a positive number.");
                }
                min = value; }
        }

        public double Max
        {
            get { return max; }
            set {
                // validation to ensure max is a positive number
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException("Max value must be a positive number.");
                }
                max = value; }
        }



        // parameterised constructor method, nodeID and sensorNodeID are strings, min and max must be inputted by user

        public Actuator(string nodeID, string sensorNodeID, double min, double max)
        {
          
            // ensures values are numbers and not infinite (e.g. can come from division or parsing edge cases)
            if (double.IsNaN(min) || double.IsNaN(max) || double.IsInfinity(min) || double.IsInfinity(max))
            {
                throw new ArgumentException("Min and Max values must be numbers. And within bounds");
            }
            // validation for min and max, ensures min < max
            if (min >= max)
            {
                throw new ArgumentException("Min value must be less than Max value.");
            }


            NodeID = nodeID;
            SensorNodeID = sensorNodeID;
            isRunning = true;   // actuator will always be running unless diabled or broken
            isActive = false;
            Min = min;
            Max = max;
        }


        // methods, will be overridden by derived classes

        // controls the actuator's state based on incoming values from the sensor, and the min and max values
        public abstract void Toggle(double currentValue);

        //sends turning on message
        public abstract void On();

        //sends turning off message
        public abstract void Off();

    }
}
