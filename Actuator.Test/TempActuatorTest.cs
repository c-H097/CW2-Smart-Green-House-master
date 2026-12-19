using SmartAgriTech;
using System;
using System.Collections.Generic;
using System.Text;

namespace Actuator.Test
{
    public class TempActuatorTest
    {
        // boundary test edge case
        [Theory]
        [InlineData(10.0)] // exactly min
        [InlineData(40.0)] // exactly max
        public void Toggle_BoundaryValues(double currentValue)
        {
            // arrange
            TempActuator actuator = new TempActuator("Node1", "Sensor1", 10.0, 40);
            // act
            actuator.Toggle(currentValue); // at boundary value
            // assert
            Assert.False(actuator.IsActive);   // actuator should not be active at boundary values
        }


        // boundary test for just below min
        [Fact]
        public void Toggle_BelowMinBoundaryValue()
        {
            // arrange
            TempActuator actuator = new TempActuator("Node1", "Sensor1", 10.0, 40.0);
            // act
            actuator.Toggle(9.9); // just below min threshold
            // assert
            Assert.True(actuator.IsActive);
        }   


        // boundary test for just above max
        [Fact]
        public void Toggle_AboveMaxBoundaryValue()
        {
            // arrange
            TempActuator actuator = new TempActuator("Node1", "Sensor1", 10.0, 40.0);
            // act
            //first make actuator active
            actuator.Toggle(40.1); // just above max threshold
            // assert
            Assert.True(actuator.IsActive);
        }


        // constructor test
        [Fact]
        public void TempActuator_Constructor_InitializesProperties()
        {
            // this test checks if the constructor of the Actuator class correctly stores the NodeID, SensorNodeID, Min, and Max, and that default values for IsActive and IsRunning are set correctly.

            // arrange
            TempActuator actuator = new TempActuator("TempActuator_Zone1", "TempSensor_Zone1", 100.0, 250.0);

            // assert
            Assert.Equal("TempActuator_Zone1", actuator.NodeID);
            Assert.Equal("TempSensor_Zone1", actuator.SensorNodeID);
            Assert.Equal(100.0, actuator.Min);
            Assert.Equal(250.0, actuator.Max);
            Assert.False(actuator.IsActive);
            Assert.True(actuator.IsRunning);
        }


        // throw exce[tion for out of range values for temperature (must be positive)
        [Theory]
        [InlineData(-10.0)] // below valid range
        public void Toggle_ThrowsArgumentOutOfRangeException(double currentValue)
        {
            // arrange
            TempActuator actuator = new TempActuator("Node1", "Sensor1", 10.0, 40.0);
            // act & assert
            Assert.Throws<ArgumentOutOfRangeException>(() => actuator.Toggle(currentValue));
        }



        // test that checks min < max
        [Fact]
        public void Constructor_ThrowsArgumentException_WhenMinGreaterThanMax()
        {
            // arrange
            // act & assert
            Assert.Throws<ArgumentException>(() => new TempActuator("Node1", "Sensor1", 40.0, 10.0));
        }




        // this tests a method Toggle() in the TempActuator class, which is a subclass of Actuator
        [Fact]

        public void Toggle_ActivatesHeaterWhenBelowMin()
        {
            // arrange
            TempActuator actuator = new TempActuator("Node1", "Sensor1", 10.0, 40.0);

            // act
            actuator.Toggle(5.0); // below min threshold

            // assert
            Assert.True(actuator.IsActive);
        }

        // this test worked successfully


        [Fact]
        public void Toggle_ActivatesCoolerWhenAboveMax()
        {
            // arrange
            TempActuator actuator = new TempActuator("Node1", "Sensor1", 10.0, 40.0);
            // act
            actuator.Toggle(45.0); // above max threshold
            // assert
            Assert.True(actuator.IsActive);
        }

        // this test worked successfully


        [Fact]
        public void Toggle_DeactivatesCoolerwhenWithinRange()
        {
           // arange act and assert
            TempActuator actuator = new TempActuator("Node1", "Sensor1", 10.0, 40.0);
            actuator.Toggle(45.0); // activate cooler
            Assert.True(actuator.IsActive); // ensure actuator is active before deactivating
           
            actuator.Toggle(15.0); // within range
           
            Assert.False(actuator.IsActive);
        }
        //works successfully


        [Fact]
        public void Toggle_DeactivatesHeaterWhenWithinRange()
        {
            // arange act and assert
            TempActuator actuator = new TempActuator("Node1", "Sensor1", 10.0, 40.0);
            actuator.Toggle(45.0); // activate cooler
            Assert.True(actuator.IsActive); // ensure actuator is active before deactivating
            
            actuator.Toggle(15.0); // within range
          
            Assert.False(actuator.IsActive);
        }


    }
}
