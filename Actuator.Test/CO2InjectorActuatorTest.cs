using SmartAgriTech;
using System;
using System.Collections.Generic;
using System.Text;

namespace Actuator.Test
{
    public class CO2InjectorActuatorTest
    {


        // Boundary test: edge case tests for Toggle() method in CO2InjectorActuator class
        [Theory]
        [InlineData(400.0)] // exactly at min threshold
        [InlineData(1500.0)] // exactly at max threshold
        public void Toggle_BoundaryValues(double currentValue)
        {
            // arrange
            CO2InjectorActuator actuator = new CO2InjectorActuator ("Node1", "Sensor1", 400.0, 1500.0);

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
            CO2InjectorActuator actuator = new CO2InjectorActuator("Node1", "Sensor1", 400.0, 1500.0);
            // act
            actuator.Toggle(399.9); // just below min threshold
            // assert
            Assert.True(actuator.IsActive);
        }


        // boundary test for just above max
        [Fact]
        public void Toggle_AboveMaxValue()
        {
            // arrange
            CO2InjectorActuator actuator = new CO2InjectorActuator("Node1", "Sensor1", 400.0, 1500.0);
            // act
            //first make actuator active
            actuator.Toggle(200.0); // below min threshold, so actuator turns on)

            actuator.Toggle(1500.1); // just above max threshold
            // assert
            Assert.False(actuator.IsActive);
        }



        // staying on actuator thats already on, so IsActive is true, and it stays true
        [Fact]
        public void Toggle_AlreadyActiveActuator()
        {
            // arrange
            CO2InjectorActuator actuator = new CO2InjectorActuator("Node1", "Sensor1", 400.0, 1500.0);
            actuator.Toggle(200.0); //    activate actuator
            // act
            actuator.Toggle(300.0); // stays on, becuase currentValue is still below min
            // assert
            Assert.True(actuator.IsActive);
        }



        // staying off actuator thats already off, so IsActive is false, and it stays false
        [Fact]
        public void Toggle_AlreadyInactiveActuator()
        {
            // arrange
            CO2InjectorActuator actuator = new CO2InjectorActuator("Node1", "Sensor1", 400.0, 1500.0);
            actuator.Toggle(800.0); //    deactivate actuator
            // act
            actuator.Toggle(750.0); // stays off.
            // assert
            Assert.False(actuator.IsActive);
        }



        // test for thrown exceptions for out of range values for CO2 concentration (must be positive)
        [Theory]
        [InlineData(-10.0)] // below valid range
        public void Toggle_ThrowsArgumentOutOfRangeException(double currentValue)
        {
            // arrange
            CO2InjectorActuator actuator = new CO2InjectorActuator("Node1", "Sensor1", 400.0, 1500.0);
            // act & assert
            Assert.Throws<ArgumentOutOfRangeException>(() => actuator.Toggle(currentValue));
        }




        // this is a normal case
        [Fact]
        public void Constructor_setIDsMinAndMax()
        {
            // this test checks if the constructor of the CO2InjectorActuator class correctly stores the NodeID, SensorNodeID, Min, and Max, and that default values for IsActive and IsRunning are set correctly.

            // arrange
            CO2InjectorActuator actuator = new CO2InjectorActuator("CO2InjectorActuator_Zone1", "CO2Sensor_Zone1", 400.0, 1500.0);

            // assert
            Assert.Equal("CO2InjectorActuator_Zone1", actuator.NodeID);
            Assert.Equal("CO2Sensor_Zone1", actuator.SensorNodeID);
            Assert.Equal(400.0, actuator.Min);
            Assert.Equal(1500.0, actuator.Max);
            Assert.False(actuator.IsActive);
            Assert.True(actuator.IsRunning);
        }


        // this test checks status of IsActive when actuator turns on, so if CO2 is too low, actuator stays on until CO2 is above max, then it turns off
        [Fact]
        public void Toggle_ActivatesCO2InjectorActuator_WhenBelowMin()
        {
            // arrange
            CO2InjectorActuator actuator = new CO2InjectorActuator("Node1", "Sensor1", 400.0, 1500.0);
            // act
            actuator.Toggle(200.0); // below min threshold
            // assert
            Assert.True(actuator.IsActive);
        }
        // this test worked successfully


        // when CO2 is above max, actuator turns off, so IsActive is false
        [Fact]
        public void Toggle_DeactivatesCO2InjectorActuator_WhenAboveMax()
        {
            // arange act and assert
            CO2InjectorActuator actuator = new CO2InjectorActuator("Node1", "Sensor1", 400.0, 1500.0);
            actuator.Toggle(200); // activate actuator first, as can only be deactivated if its currently active
            Assert.True(actuator.IsActive); // ensure actuator is active before deactivating

            actuator.Toggle(1600.0); // above max threshold
  
            Assert.False(actuator.IsActive);
        }
        // this test worked successfully  


        // Polymorphism: one call through the base type, a different result for each subclass, This test calls Toggle(35.0) on a TempActuator and a CO2InjectorActuator through the shared Actuator base type, and checks that each subclass reacts in its own way (the temperature actuator switches on, the CO2 injector stays off).
        [Fact]
        public void Toggle_ReadingAboveMax_EachActuatorRespondsInItsOwnWay()
        {
            // arrange
            TempActuator temp = new TempActuator("T1", "S1", 10.0, 30.0);
            CO2InjectorActuator co2 = new CO2InjectorActuator("C1", "S2", 10.0, 30.0);

            List<SmartAgriTech.Actuator> actuators = new List<SmartAgriTech.Actuator> { temp, co2 };

            // act, the same call on both, made through the base type
            foreach (SmartAgriTech.Actuator actuator in actuators)
            {
                actuator.Toggle(35.0); // above Max for both
            }

            // assert,  each react differently
            Assert.True(temp.IsActive);   // temperature -> cooler switches on
            Assert.False(co2.IsActive);   //CO2 -> above Max, so the injector stays off
        }


    }


}
