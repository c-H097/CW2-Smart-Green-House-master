using SmartAgriTech;
using System;
using System.Collections.Generic;
using System.Text;

namespace Actuator.Test
{
    public class HumidityActuatorTest
    {


        // Boundary test: edge case tests for Toggle() method in TempActuator class
        [Theory]
        [InlineData(30.0)] // exactly at min threshold
        [InlineData(70.0)] // exactly at max threshold
        public void Toggle_BoundaryValues(double currentValue)
        {
            // arrange
            HumidityActuator actuator = new HumidityActuator("Node1", "Sensor1", 30.0, 70.0);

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
            HumidityActuator actuator = new HumidityActuator("Node1", "Sensor1", 30.0, 70.0);
            // act
            actuator.Toggle(29.9); // just below min threshold
            // assert
            Assert.True(actuator.IsActive);
        }


        // boundary test for just above max
        [Fact]
        public void Toggle_AboveMaxValue()
        {
            // arrange
            HumidityActuator actuator = new HumidityActuator("Node1", "Sensor1", 30.0, 70.0);
            // act
            //first make actuator active
            actuator.Toggle(20.0); // below min threshold, so actuator turns on)

            actuator.Toggle(70.1); // just above max threshold
            // assert
            Assert.False(actuator.IsActive);
        }



        // test thrown out of range exceptions for input values for humidity (must be 0-100)
        [Theory]
        [InlineData(-1.0)] // below valid range
        [InlineData(101.0)] // above valid range
        public void Toggle_ThrowsArgumentOutOfRangeException(double currentValue)
        {
            // arrange
            HumidityActuator actuator = new HumidityActuator("Node1", "Sensor1", 30.0, 70.0);
            // act & assert
            Assert.Throws<ArgumentOutOfRangeException>(() => actuator.Toggle(currentValue));
        }




        // staying on actuator thats already on, so IsActive is true, and it stays true
        [Fact]
        public void Toggle_AlreadyActiveActuator()
        {
            // arrange
            HumidityActuator actuator = new HumidityActuator("Node1", "Sensor1", 30.0, 70.0);
            actuator.Toggle(20.0); //    activate actuator
            // act
            actuator.Toggle(25.0); // stays on, becuase currentValue is still below min.
            // assert
            Assert.True(actuator.IsActive);
        }



        // staying off actuator thats already off, so IsActive is false, and it stays false
        [Fact]
        public void Toggle_AlreadyInactiveActuator()
        {
            // arrange
            HumidityActuator actuator = new HumidityActuator("Node1", "Sensor1", 30.0, 70.0);
            actuator.Toggle(80.0); //    deactivate actuator
            // act
            actuator.Toggle(75.0); // stays off, becuase currentValue is still above max.
            // assert
            Assert.False(actuator.IsActive);
        }








        // this is a normal case
        [Fact]
        public void Constructor_setsIDsMinAndMax()
        {
            // this test checks if the constructor of the HumidityActuator class correctly stores the NodeID, SensorNodeID, Min, and Max, and that default values for IsActive and IsRunning are set correctly.

            // arrange
            HumidityActuator actuator = new HumidityActuator("HumidityActuator_Zone1", "HumiditySensor_Zone1", 30.0, 70.0);

            // assert
            Assert.Equal("HumidityActuator_Zone1", actuator.NodeID);
            Assert.Equal("HumiditySensor_Zone1", actuator.SensorNodeID);
            Assert.Equal(30.0, actuator.Min);
            Assert.Equal(70.0, actuator.Max);
            Assert.False(actuator.IsActive);
            Assert.True(actuator.IsRunning);
        }


        // this test checks status of IsActive when actuator turns on, so if humidity is too low, actuator stays on until humidity is above max, then it turns off
        [Fact]
        public void Toggle_ActivatesHumidityActuator_WhenBelowMin()
        {
            // arrange
            HumidityActuator actuator = new HumidityActuator("Node1", "Sensor1", 30.0, 70.0);
            // act
            actuator.Toggle(20.0); // below min threshold
            // assert
            Assert.True(actuator.IsActive);
        }
        // this test worked successfully


        // when humidity is above max, actuator turns off, so IsActive is false
        [Fact]
        public void Toggle_DeactivatesHumidityActuator_WhenAboveMax()
        {
            // arange act and assert
            HumidityActuator actuator = new HumidityActuator("Node1", "Sensor1", 30.0, 70.0);
            actuator.Toggle(20.0); // activate actuator first, as can only be deactivated if its currently active
            Assert.True(actuator.IsActive); // ensure actuator is active before deactivating

            actuator.Toggle(80.0); // above max threshold
            Assert.False(actuator.IsActive);
        }
        // this test worked successfully        


    }
}
