using System.Runtime;
using System.Runtime.CompilerServices;

namespace GreenHouseController.Tests
{
    public class AddSensorActuatorPairTests
    {
        private readonly SmartAgriTech.GreenHouseController controller;

        public AddSensorActuatorPairTests()
        {
            controller = new SmartAgriTech.GreenHouseController();
        }

        // 1. normal
        [Fact]
        public void AddSensorActuatorPair_ValidInput_AddsSensorAndActuator()
        {
            controller.AddSensorActuatorPair(1, 5, 10, 30);
            Assert.Equal(1, controller.SensorCount);
            Assert.Equal(1, controller.ActuatorCount);
        }

        // 2. normal
        public void AddSensorActuatorPair_DifferentTypesSameZone_AddsBoth()
        {
            controller.AddSensorActuatorPair(1, 5, 10, 30);
            controller.AddSensorActuatorPair(2, 5, 100, 500);

            Assert.Equal(2, controller.SensorCount);
            Assert.Equal(2, controller.ActuatorCount);
        }

        // 3. boundary -> accepted
        [Theory]
        [InlineData(1)]
        [InlineData(100)]
        public void AddSensorActuatorPair_ZoneAtLimits_IsAccepted(int zone)
        {
            controller.AddSensorActuatorPair(1, zone, 10, 30);
            Assert.Equal(1, controller.SensorCount);
        }

        // 4. boundary -> refused
        [Theory]
        [InlineData(0)]
        [InlineData(101)]
        public void AddSensorActuatorPair_ZoneOutOfLimits_Throws(int zone)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => controller.AddSensorActuatorPair(1, zone, 10, 30));
        }

        // 5. invalid input
        [Fact]
        public void AddSensorActuatorPair_MinNotLessThanMax_Throws()
        {
            Assert.Throws<ArgumentException>(
                () => controller.AddSensorActuatorPair(1, 5, 30, 10));
        }

        // 6. invalid input
        [Fact]
        public void AddSensorActuatorPair_DuplicateSensor_Throws()
        {
            controller.AddSensorActuatorPair(1, 5, 10, 30);

            Assert.Throws<ArgumentException>(
                () => controller.AddSensorActuatorPair(1, 5, 10, 30));
        }
    }

    public class UpdateReadingTests
    {
        private readonly SmartAgriTech.GreenHouseController controller;
        private const string Id = "SoilMoistSensor_Zone1";

        public UpdateReadingTests()
        {
            controller = new SmartAgriTech.GreenHouseController();
            controller.AddSensorActuatorPair(4, 1, 20, 60);
        }

        // 1. normal -> below min
        [Fact]
        public void UpdateReading_BelowMin_DoesNotThrow()
        {
            controller.UpdateReading(Id, 10);
        }

        // 2. normal -> in range
        [Fact]
        public void UpdateReading_InRange_DoesNotThrow()
        {
            controller.UpdateReading(Id, 40);
        }

        // 3. boundary -> accepted
        [Theory]
        [InlineData(0)]
        [InlineData(10000)]
        public void UpdateReading_AtLimits_IsAccepted(double value)
        {
            controller.UpdateReading(Id, value);
        }

        // 4. boundary --> refused
        [Theory]
        [InlineData(-0.1)]
        [InlineData(10000.1)]
        public void UpdateReading_OutsideLimits_Throws(double value)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => controller.UpdateReading(Id, value));
        }

        // 5.invalid input
        [Fact]
        public void UpdateReading_UnknownSensor_Throws()
        {
            Assert.Throws<ArgumentException>(
                () => controller.UpdateReading("Nope", 10));
        }

        // 6. invalid input 
        [Fact]
        public void UpdateReading_EmptyNode_Throws()
        {
            Assert.Throws<ArgumentException>(
                () => controller.UpdateReading("", 10));
        }
    }

    public class RemovePairTests
    {
        private readonly SmartAgriTech.GreenHouseController controller;

        public RemovePairTests()
        {
            controller = new SmartAgriTech.GreenHouseController();
            controller.AddSensorActuatorPair(1, 1, 10, 30); // TempSensor_Zone1
            controller.AddSensorActuatorPair(1, 2, 10, 30); // TempSensor_Zone2
            controller.AddSensorActuatorPair(1, 3, 10, 30); // TempSensor_Zone3
        }

        // 1. normal
        [Fact]
        public void RemovePair_KnownId_RemovesSensorAndActuator()
        {
            controller.RemovePair("TempSensor_Zone2");

            Assert.Equal(2, controller.SensorCount);
            Assert.Equal(2, controller.ActuatorCount);
        }

        // 2. normal 
        [Fact]
        public void RemovePair_ThenAddSameZone_IsAccepted()
        {
            controller.RemovePair("TempSensor_Zone2");
            controller.AddSensorActuatorPair(1, 2, 10, 30);

            Assert.Equal(3, controller.SensorCount);
        }

        // 3. boundary -> first and last
        [Theory]
        [InlineData("TempSensor_Zone1")]
        [InlineData("TempSensor_Zone3")]
        public void RemovePair_FirstAndLast_LeavesTheOthers(string id)
        {
            controller.RemovePair(id);

            Assert.Equal(2, controller.SensorCount);
            Assert.Equal(2, controller.ActuatorCount);
        }

        // 4. boundary -> remove one then eeverything to see how empty lists handled
        [Theory]
        [InlineData(1)]
        [InlineData(3)]
        public void RemovePair_RemovingPairs_UpdatesCounts(int howMany)
        {
            for (int zone = 1; zone <= howMany; zone++)
            {
                controller.RemovePair("TempSensor_Zone" + zone);
            }

            Assert.Equal(3 - howMany, controller.SensorCount);
            Assert.Equal(3 - howMany, controller.ActuatorCount);
        }

        // 5. invalid input -> remove same pair twice
        [Fact]
        public void RemovePair_AlreadyRemoved_Throws()
        {
            controller.RemovePair("TempSensor_Zone2");

            Assert.Throws<ArgumentException>(() => controller.RemovePair("TempSensor_Zone2"));
        }

        // 6. invalid input
        [Fact]
        public void RemovePair_EmptyId_Throws()
        {
            Assert.Throws<ArgumentException>(() => controller.RemovePair("   "));
        }
    }

}
