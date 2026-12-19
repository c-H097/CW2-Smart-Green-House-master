using SmartAgriTech;
using System;
using System.Collections.Generic;
using System.Text;

namespace Actuator.Test
{
    public class LightActuatorTest
    {
        // Boundary test: edge case tests for Toggle() method in LightActuator class
        [Theory]
        [InlineData(100.0)] // exactly at min threshold
        [InlineData(250.0)] // exactly at max threshold
        public void Toggle_BoundaryValues(double currentValue)
        {
            // arrange
            LightActuator actuator = new LightActuator ("Node1", "Sensor1", 100.0, 250.0);

            // act
            actuator.Toggle(currentValue); // at boundary value


            // assert
            Assert.False(actuator.IsActive);
        }
        



        // boundary test for just below min 
        [Fact]
        public void Toggle_OutOfRangeValues()
        {
            // arrange
            LightActuator actuator = new LightActuator("Node1", "Sensor1", 100.0, 250.0);
            // act
            actuator.Toggle(99.9); // just below min threshold
            // assert
            Assert.True(actuator.IsActive);
        }


        // boundary test for just above max
        [Fact]
        public void Toggle_AboveMaxValue()
        {
            // arrange
            LightActuator actuator = new LightActuator("Node1", "Sensor1", 100.0, 250.0);
            // act
            //first make actuator active
            actuator.Toggle(90.0); // at min threshold, so actuator turns on

            actuator.Toggle(250.1); // just above max threshold
            // assert
            Assert.False(actuator.IsActive);
        }

        

        // staying on actuator thats already on, so IsActive is true, and it stays true
        [Fact]
        public void Toggle_AlreadyActiveActuator()
        {
            // arrange
            LightActuator actuator = new LightActuator("Node1", "Sensor1", 100.0, 250.0);
            actuator.Toggle(50.0); //    activate actuator
            // act
            actuator.Toggle(80.0); // stays on, becuase currentValue is still below min
            // assert
            Assert.True(actuator.IsActive);
        }



        // staying off actuator thats already off, so IsActive is false, and it stays false
        [Fact]
        public void Toggle_AlreadyInactiveActuator()
        {
            // arrange
            LightActuator actuator = new LightActuator("Node1", "Sensor1", 100.0, 250.0);
            actuator.Toggle(260.0); //    deactivate actuator
            // act
            actuator.Toggle(255.0); // stays off.
            // assert
            Assert.False(actuator.IsActive);
        }



        // test for thrown exceptions for out of range values for light intensity (must be positive)
        [Theory]
        [InlineData(-10.0)] // below valid range
        public void Toggle_ThrowsArgumentOutOfRangeException(double currentValue)
        {
            // arrange
            LightActuator actuator = new LightActuator("Node1", "Sensor1", 100.0, 250.0);
            // act & assert
            Assert.Throws<ArgumentOutOfRangeException>(() => actuator.Toggle(currentValue));
        }




        // this is a normal case
        [Fact]
        public void Constructor_setIDsMinAndMax()
        {
            // this test checks if the constructor of the LightActuator class correctly stores the NodeID, SensorNodeID, Min, and Max, and that default values for IsActive and IsRunning are set correctly.

            // arrange
            LightActuator actuator = new LightActuator("LightActuator_Zone1", "LightSensor_Zone1", 100.0, 250.0);

            // assert
            Assert.Equal("LightActuator_Zone1", actuator.NodeID);
            Assert.Equal("LightSensor_Zone1", actuator.SensorNodeID);
            Assert.Equal(100.0, actuator.Min);
            Assert.Equal(250.0, actuator.Max);
            Assert.False(actuator.IsActive);
            Assert.True(actuator.IsRunning);
        }


        // this test checks status of IsActive when actuator turns on, so if light intensity is too low, actuator stays on until it's above max, then it turns off
        [Fact]
        public void Toggle_ActivatesLightActuator_WhenBelowMin()
        {
            // arrange
            LightActuator actuator = new LightActuator("Node1", "Sensor1", 100.0, 250.0);
            // act
            actuator.Toggle(50.0); // below min threshold
            // assert
            Assert.True(actuator.IsActive);
        }


        // when light intensity is above max, actuator turns off, so IsActive is false
        [Fact]
        public void Toggle_DeactivatesLightActuator_WhenAboveMax()
        {
            // arange act and assert
            LightActuator actuator = new LightActuator("Node1", "Sensor1", 100.0, 250.0);

            actuator.Toggle(50.0); // activate actuator first, as can only be deactivated if its currently active
            Assert.True(actuator.IsActive); // ensure actuator is active before deactivating
            actuator.Toggle(300.0); // above max threshold

            Assert.False(actuator.IsActive);
        }
        // this test worked successfully  



    }
}
