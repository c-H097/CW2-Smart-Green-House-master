using SmartAgriTech;
using System;
using System.Collections.Generic;
using System.Text;

namespace Actuator.Test
{
    public class IrrigationActuatorTest
    {
        // Boundary test: edge case tests for Toggle() method in CO2InjectorActuator class
        [Theory]
        [InlineData(20.0)] // exactly at min threshold
        [InlineData(40.0)] // exactly at max threshold
        public void Toggle_BoundaryValues(double currentValue)
        {
            // arrange
            IrrigationActuator actuator = new IrrigationActuator("Node1", "Sensor1", 20.0, 40.0);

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
            IrrigationActuator actuator = new IrrigationActuator("Node1", "Sensor1", 20.0, 40.0);
            // act
            actuator.Toggle(19.9); // just below min threshold
            // assert
            Assert.True(actuator.IsActive);
        }


        // boundary test for just above max
        [Fact]
        public void Toggle_AboveMaxValue()
        {
            // arrange
            IrrigationActuator actuator = new IrrigationActuator("Node1", "Sensor1", 20.0, 40.0);
            // act
            //first make actuator active
            actuator.Toggle(10.0); // below min threshold, so actuator turns on)

            actuator.Toggle(40.1); // just above max threshold
            // assert
            Assert.False(actuator.IsActive);
        }



        // staying on actuator thats already on, so IsActive is true, and it stays true
        [Fact]
        public void Toggle_AlreadyActiveActuator()
        {
            // arrange
            IrrigationActuator actuator = new IrrigationActuator("Node1", "Sensor1", 20.0, 40.0);
            actuator.Toggle(10.0); //    activate actuator
            // act
            actuator.Toggle(12.0); // stays on, becuase currentValue is still below min
            // assert
            Assert.True(actuator.IsActive);
        }



        // staying off actuator thats already off, so IsActive is false, and it stays false
        [Fact]
        public void Toggle_AlreadyInactiveActuator()
        {
            // arrange
            IrrigationActuator actuator = new IrrigationActuator("Node1", "Sensor1", 20.0, 40.0);
            actuator.Toggle(45.0); //    deactivate actuator
            // act
            actuator.Toggle(42.0); // stays off.
            // assert
            Assert.False(actuator.IsActive);
        }



        // test for thrown exceptions for out of range values for soil moisture (must be positive)
        [Theory]
        [InlineData(-10.0)] // below valid range
        public void Toggle_ThrowsArgumentOutOfRangeException(double currentValue)
        {
            // arrange
            IrrigationActuator actuator = new IrrigationActuator("Node1", "Sensor1", 20.0, 40.0);
            // act & assert
            Assert.Throws<ArgumentOutOfRangeException>(() => actuator.Toggle(currentValue));
        }




        // test for thrown exception, NaN and infinite calues
        [Theory]
        [InlineData(double.NaN, 1500.0)] // this means that the min value is NaN, which is invalid
        [InlineData(double.PositiveInfinity, 1500.0)] // positive infinity
        [InlineData(double.NegativeInfinity, 1500.0)] // negative infinity
        [InlineData(400.0, double.PositiveInfinity)] // positive infinity
        public void Constructor_ArgThrowInfinite_NaN(double min, double max)
        {
            // arrange, act & assert
            Assert.Throws<ArgumentException>(() => new IrrigationActuator("Node1", "Sensor1", min, max));
        }


        // this is a normal case
        [Fact]
        public void Constructor_setIDsMinAndMax()
        {
            // this test checks if the constructor of the CO2InjectorActuator class correctly stores the NodeID, SensorNodeID, Min, and Max, and that default values for IsActive and IsRunning are set correctly.

            // arrange
            IrrigationActuator actuator = new IrrigationActuator("IrrigationActuator_Zone1", "IrrigationSensor_Zone1", 20.0, 40.0);

            // assert
            Assert.Equal("IrrigationActuator_Zone1", actuator.NodeID);
            Assert.Equal("IrrigationSensor_Zone1", actuator.SensorNodeID);
            Assert.Equal(20.0, actuator.Min);
            Assert.Equal(40.0, actuator.Max);
            Assert.False(actuator.IsActive);
            Assert.True(actuator.IsRunning);
        }


        // this test checks status of IsActive when actuator turns on, so if soil moisture is too low, actuator stays on until it's above max, then it turns off
        [Fact]
        public void Toggle_ActivatesIrrigationActuator_WhenBelowMin()
        {
            // arrange
            IrrigationActuator actuator = new IrrigationActuator("Node1", "Sensor1", 20.0, 40.0);
            // act
            actuator.Toggle(15.0); // below min threshold
            // assert
            Assert.True(actuator.IsActive);
        }
        // this test worked successfully


        // when soil moisture is above max, actuator turns off, so IsActive is false
        [Fact]
        public void Toggle_DeactivatesIrrigationActuator_WhenAboveMax()
        {
            // arange act and assert
            IrrigationActuator actuator = new IrrigationActuator("Node1", "Sensor1", 20.0, 40.0);
            actuator.Toggle(10.0); // activate actuator first, as can only be deactivated if its currently active
            Assert.True(actuator.IsActive); // ensure actuator is active before deactivating

            actuator.Toggle(45.0); // above max threshold
      
            Assert.False(actuator.IsActive);
        }
        // this test worked successfully  



    }
}
