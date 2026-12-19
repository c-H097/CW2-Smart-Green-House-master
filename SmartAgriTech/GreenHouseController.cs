using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Text;

namespace SmartAgriTech
{
    public class GreenHouseController
    {
        // private fields

        // The controller keeps a list of sensors & acutators
        private List<Sensor> sensors = new List<Sensor>();
        private List<Actuator> actuators = new List<Actuator>();

        private SecurityManager security = new SecurityManager();

        private SystemLogger logger = new SystemLogger();


        // For unit testing - because methods are private
        public int SensorCount
        {
            get { return sensors.Count; }
        }

        public int ActuatorCount
        {
            get { return actuators.Count; }
        }

        public void AddSensorActuatorPair(int type, int zoneNo, double min, double max)
        {
            if (zoneNo < 1 || zoneNo > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(zoneNo), "Zone number must be between 1 and 100.");
            }

            Sensor newSensor = CreateSensor(type, zoneNo);

            foreach (Sensor sensor in sensors)
            {
                if (sensor.NodeID == newSensor.NodeID)
                {
                    throw new ArgumentException("Sensor already exists");
                }
            }

            Actuator newActuator = CreateActuator(type, newSensor.NodeID, min, max);

            sensors.Add(newSensor);
            actuators.Add(newActuator);
        }

        public void UpdateReading(string nodeID, double value)
        {
            Sensor sensor = sensors.Find(s => s.NodeID == nodeID);
            if (sensor == null)
            {
                throw new ArgumentException("No sensor with that NodeID");
            }

            sensor.ReadTelemetry(value);

            Actuator actuator = FindAcutator(sensor);
            if (actuator != null)
            {
                actuator.Toggle(value);
            }
        }

        public void RemovePair(string nodeID)
        {
            if (string.IsNullOrWhiteSpace(nodeID))
            {
                throw new ArgumentException("NodeID cannot be empty.");
            }

            Sensor sensor = sensors.Find(s => s.NodeID == nodeID);
            if (sensor == null)
            {
                throw new ArgumentException("No sensor with that NodeID.");
            }

            Actuator actuator = FindAcutator(sensor);
            if (actuator != null)
            {
                actuators.Remove(actuator);
            }
            sensors.Remove(sensor);
        }


        // ==== Device Operations ====

        // methods releated to SecurityManger

        private bool SuccessfullyCreateAccount(string username, string password)
        {
            return security.CreateAccount(username, password);
        }

        private bool SuccessfullyLogIn(string username, string password)
        {
            return security.AuthoriseUser(username, password);
        }

        private void LogOut()
        {
            security.LogOut();
        }

        private bool AdminUser()
        {
            return security.IsAdmin();
        }

        private bool GiveAdminPrivileges(string code)
        {
            return security.MakeAdmin(code);
        }

        // methods related to SystemLogger
        private void InfoLog(string message)
        {
            logger.LogEvent($"INFO: {message}");
        }

        private void WarningLog(string message)
        {
            logger.LogEvent($"WARNING: {message}");
        }

        // method to view Logs
        private void ViewLogs()
        {
            logger.PrintLogs();
        }

        // method to view Warnings
        private void ViewWarnings()
        {
            logger.PrintWarnings();
        }

        // method to clear log history
        private void ClearLogHistory()
        {
            logger.ClearLogs();
        }

        // method to search keyword in log
        private void SearchKeywordInLog(string keyword)
        {
            logger.SearchLogs(keyword);
        }

        // methods related to Sensor
        private Sensor CreateSensor(int type, int zoneNo)
        {
            switch (type)
            {
                case 1:
                    return new Sensor.TemperatureSensor($"TempSensor_Zone{zoneNo}");
                case 2:
                    return new Sensor.LightSensor($"LightSensor_Zone{zoneNo}");
                case 3:
                    return new Sensor.HumiditySensor($"HumiditySensor_Zone{zoneNo}");
                case 4:
                    return new Sensor.SoilMoistureSensor($"SoilMoistSensor_Zone{zoneNo}");
                case 5:
                    return new Sensor.CO2ConcentrationSensor($"CO2ConcSensor_Zone{zoneNo}");
                default:
                    throw new ArgumentException("Invalid sensor type.");
            }
        }

        private void ReadSensorTelemetry(Sensor sensor, double reading)
        {
            sensor.ReadTelemetry(reading);
        }

        private double SensorAverage(Sensor sensor)
        {
            return sensor.CalculateAverage();
        }

        private void ResetSensorReadings(Sensor sensor)
        {
            sensor.ResetValues();
            sensor.CurrentValue = 0;
        }

        // methods related to Actuator
        private Actuator CreateActuator(int type, string sensorNodeID, double min, double max)
        {
            switch (type)
            {
                case 1:
                    return new TempActuator($"TempActuator_{sensorNodeID}", sensorNodeID, min, max);
                case 2:
                    return new LightActuator($"LightActuator_{sensorNodeID}", sensorNodeID, min, max);
                case 3:
                    return new HumidityActuator($"HumidityActuator_{sensorNodeID}", sensorNodeID, min, max);
                case 4:
                    return new IrrigationActuator($"IrrigationActuator_{sensorNodeID}", sensorNodeID, min, max);
                case 5:
                    return new CO2InjectorActuator($"CO2InjectorActuator_{sensorNodeID}", sensorNodeID, min, max);
                default:
                    throw new ArgumentException("Invalid actuator type.");
            }
        }

        private void ToggleActuator(Actuator actuator, double currentValue)
        {
            actuator.Toggle(currentValue);
        }

        private void SwitchOffActuator(Actuator actuator)
        {
            actuator.Off();
        }

        // ==== Menu Methods ===

        // method that calls everything in order
        public void Run()
        {
            bool running = true;
            while (running)
            {
                StartMenu();
                int choice = ReadChoice("Enter your choice: ", 1, 3);

                switch (choice)
                {
                    case 1:
                        CreateAccountMenu();
                        break;
                    case 2:
                        if (LogInMenu())
                        {
                            if (AdminUser())
                            {
                                AdminDashboard();
                            }
                            else
                            {
                                StandardDashboard();
                            }

                            LogOut();
                            InfoLog("User logged out.");
                        }
                        break;
                    case 3:
                        running = false;
                        Console.WriteLine("Exiting Emerald Agri-Tech OS. Goodbye!");
                        break;
                }
            }
        }

        // method to display start menu before log in or account creation
        private void StartMenu()
        {
            Console.WriteLine();
            Console.WriteLine("=== Emerald Agri-Tech OS (Legacy Build 0.1) ===");
            Console.WriteLine("1. Create an account");
            Console.WriteLine("2. Log In");
            Console.WriteLine("3. Exit");
        }

        // method to get create account user input
        private void CreateAccountMenu()
        {
            bool accountCreated = false;

            while (accountCreated == false)
            {
                Console.WriteLine("=== Create an Account ===");
                Console.Write("Enter Username: ");
                string username = (Console.ReadLine() ?? "").Trim();
                Console.Write("Enter Password: ");
                string password = Console.ReadLine() ?? "";

                try
                {
                    accountCreated = SuccessfullyCreateAccount(username, password);
                }
                catch (OverflowException ex)
                {
                    Console.WriteLine($"Account couldn't be created: {ex.Message}");
                    WarningLog("Account creation error: " + ex.Message);
                    return;
                }

                if (accountCreated)
                {
                    Console.WriteLine("Account created successfully!");
                    InfoLog($"Account successfully created for user: {username}");

                }
                else
                {
                    Console.WriteLine("Account creation failed.");
                    WarningLog($"Failed to create account for user: {username}");

                    int choice = ReadChoice("1. Try again\n2. Back\nEnter your choice: ", 1, 2);
                    if (choice == 2)
                    {
                        return;
                    }
                }
            }
        }

        // method to login
        private bool LogInMenu()
        {
            while (true)
            {
                Console.WriteLine("=== Log In ===");
                Console.Write("Enter Username: ");
                string username = (Console.ReadLine() ?? "").Trim();
                Console.Write("Enter Password: ");
                string password = Console.ReadLine() ?? "";

                if (SuccessfullyLogIn(username, password))
                {
                    Console.WriteLine("Login successful!");
                    InfoLog($"User {username} logged in successfully.");
                    return true;
                }
                else
                {
                    Console.WriteLine("Login failed. Please check your credentials.");
                    WarningLog($"Failed login attempt for user: {username}");

                    int choice = ReadChoice("1. Try again\n2. Back\nEnter your choice: ", 1, 2);
                    if (choice == 2)
                    {
                        return false;
                    }
                }
            }
        }

        // Standard dashboard
        private void StandardDashboard()
        {
            bool loggedIn = true;

            while (loggedIn)
            {
                Console.WriteLine();
                Console.WriteLine("=== Standard Dashboard ===");
                Console.WriteLine("1. View All Sensor-Actuator Pairs");
                Console.WriteLine("2. Add Sensor-Actuator Pair");
                Console.WriteLine("3. Update Sensor Readings");
                Console.WriteLine("4. View Average of Sensor Readings");
                Console.WriteLine("5. View Log History");
                Console.WriteLine("6. View Warnings");
                Console.WriteLine("7. Search Log History");
                Console.WriteLine("8. Become Admin User");
                Console.WriteLine("9. Log Out");


                int choice = ReadChoice("Enter your choice: ", 1, 9);

                switch (choice)
                {
                    case 1:
                        ViewSensors();
                        break;
                    case 2:
                        AddSensor();
                        break;
                    case 3:
                        UpdateSensorReadings();
                        break;
                    case 4:
                        ViewAverage();
                        break;
                    case 5:
                        ViewLogs();
                        break;
                    case 6:
                        ViewWarnings();
                        break;
                    case 7:
                        SearchLogHistory();
                        break;
                    case 8:
                        if (BecomeAdmin())
                        {
                            loggedIn = false;
                        }
                        break;
                    case 9:
                        loggedIn = false;
                        break;
                }
            }
        }

        // Admin dashboard
        private void AdminDashboard()
        {
            bool loggedIn = true;

            while (loggedIn)
            {
                Console.WriteLine();
                Console.WriteLine("=== Admin Dashboard ===");
                Console.WriteLine("1. View All Sensor-Actuator Pairs");
                Console.WriteLine("2. Add Sensor-Actuator Pair");
                Console.WriteLine("3. Remove Sensor-Actuator Pair");
                Console.WriteLine("4. Update Sensor Readings");
                Console.WriteLine("5. View Average of Sensor Readings");
                Console.WriteLine("6. Reset Sensor Readings");
                Console.WriteLine("7. View Log History");
                Console.WriteLine("8. View Warnings");
                Console.WriteLine("9. Search Log History");
                Console.WriteLine("10. Clear Log History");
                Console.WriteLine("11. Log Out");

                int choice = ReadChoice("Enter your choice: ", 1, 11);

                switch (choice)
                {
                    case 1:
                        ViewSensors();
                        break;
                    case 2:
                        AddSensor();
                        break;
                    case 3:
                        RemoveSensor();
                        break;
                    case 4:
                        UpdateSensorReadings();
                        break;
                    case 5:
                        ViewAverage();
                        break;
                    case 6:
                        ResetSensor();
                        break;
                    case 7:
                        ViewLogs();
                        break;
                    case 8:
                        ViewWarnings();
                        break;
                    case 9:
                        SearchLogHistory();
                        break;
                    case 10:
                        ClearLogHistory();
                        break;
                    case 11:
                        loggedIn = false;
                        break;
                }
            }
        }


        // method to read choice that can be applied for all menus 
        private int ReadChoice(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";
                Console.WriteLine();
                int value;
                if (!int.TryParse(input, out value))
                {
                    Console.WriteLine("Please type a whole number.");
                }
                else if (value < min || value > max)
                {
                    Console.WriteLine($"Please type a number from {min} to {max}.");
                }
                else
                {
                    return value;
                }
            }
        }

        // method to add Sensor-Actuator pair

        private void AddSensor()
        {
            int zoneNo = 0;
            bool validZone = false;
            while (validZone == false)
            {
                Console.WriteLine("Enter zone number for the sensor-acutator pair (1 to 100): ");
                if (int.TryParse(Console.ReadLine() ?? "", out zoneNo) && zoneNo >= 1 && zoneNo <= 100)
                {
                    validZone = true;
                }
                else
                {
                    Console.WriteLine("Please enter a zone number between 1 and 100");
                }
            }

            // get type of sensor to add
            Console.WriteLine("--- Types Of Sensors ---");
            Console.WriteLine("1. Temperature Sensor");
            Console.WriteLine("2. Light Sensor");
            Console.WriteLine("3. Humidity Sensor");
            Console.WriteLine("4. Soil Moisture Sensor");
            Console.WriteLine("5. CO2 Concentration Sensor");
            int sensorType = ReadChoice("Enter the type of sensor to add: ", 1, 5);

            Sensor newSensor = CreateSensor(sensorType, zoneNo);

            foreach (Sensor sensor in sensors)
            {
                if (sensor.NodeID == newSensor.NodeID)
                {
                    Console.WriteLine($"Sensor already exists.");
                    WarningLog("Attempted to add a sensor that already exists.");
                    return;
                }
            }

            // add respective actuator to list
            // keep looping until actuator created to sensor isn't left alone
            Console.WriteLine("Add Respective Actuator for the Sensor");
            Actuator newActuator = null;
            bool createActuator = false;

            while (createActuator == false)
            {
                Console.WriteLine("Set actuator's minimum value");
                double min;
                while (!double.TryParse(Console.ReadLine() ?? "", out min))
                {
                    Console.WriteLine("Please enter valid minimum");
                }

                Console.WriteLine("Set actuator's maximum value");
                double max;
                while (!double.TryParse(Console.ReadLine() ?? "", out max))
                {
                    Console.WriteLine("Please enter valid maximum");
                }

                try
                {
                    newActuator = CreateActuator(sensorType, newSensor.NodeID, min, max);
                    createActuator = true;
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Actuator could not be added: {ex.Message}");
                    WarningLog($"Actuator could not be added");

                    int choice = ReadChoice("1. Try again\n2. Back to Dashboard\nEnter your choice: ", 1, 2);
                    if (choice == 2)
                    {
                        return;
                    }
                }
            }

            sensors.Add(newSensor);
            actuators.Add(newActuator);
            Console.WriteLine($"Sensor {newSensor.NodeID} and Actuator {newActuator.NodeID} added successfully.");
            InfoLog($"Sensor {newSensor.NodeID} and actuator {newActuator.NodeID} added successfully.");
        }

        // method to update sensor readings
        private void UpdateSensorReadings()
        {
            Sensor selectedSensor = PickSensor();
            if (selectedSensor == null)
            {
                return; // No sensors available
            }

            double updatedValue = 0;
            bool validReading = false;
            while (validReading == false)
            {
                Console.WriteLine($"Enter new sensor reading for {selectedSensor.NodeID}");
                if (!double.TryParse(Console.ReadLine() ?? "", out updatedValue))
                {
                    Console.WriteLine("Please enter a valid number.");

                }
                else
                {

                    try
                    {
                        ReadSensorTelemetry(selectedSensor, updatedValue);
                        validReading = true;
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine($"Invalid value entered: {ex.Message}");
                        WarningLog($"Invalid value entered for sensor {selectedSensor.NodeID}");

                    }
                }
            }
            Console.WriteLine($"Sensor reading updated for sensor {selectedSensor.NodeID}: {updatedValue}");
            InfoLog($"Sensor reading updated for sensor {selectedSensor.NodeID}: {updatedValue}");

            Actuator actuator = FindAcutator(selectedSensor);

            if (actuator == null)
            {
                Console.WriteLine($"There is no paired actuator to this sensor. Please remove this sensor {selectedSensor.NodeID}.");
                return;
            }

            try
            {
                ToggleActuator(actuator, updatedValue);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Actuator can't use this reading: {ex.Message}");
                WarningLog($"Actuator {actuator.NodeID} rejected reading {updatedValue} from sensor {selectedSensor.NodeID}");
                return;
            }

            string state;
            if (actuator.IsActive)
            {
                state = "ON";
            }
            else
            {
                state = "OFF";
            }
            Console.WriteLine($"Actuator {actuator.NodeID} is {state}");
        }

        private void ViewAverage()
        {
            Sensor selectedSensor = PickSensor();
            if (selectedSensor == null)
            {
                return; // No sensors available
            }

            Console.WriteLine($"Average reading for {selectedSensor.NodeID}: {SensorAverage(selectedSensor)}");
            InfoLog($"Average reading for {selectedSensor.NodeID}: {SensorAverage(selectedSensor)}");
        }

        // method to remove sensor-actuator pair
        private void RemoveSensor()
        {
            Sensor selectedSensor = PickSensor();
            if (selectedSensor == null)
            {
                return; // No sensors available
            }
            Actuator actuator = FindAcutator(selectedSensor);
            if (actuator != null)
            {
                actuators.Remove(actuator);
                Console.WriteLine($"Actuator {actuator.NodeID} removed successfully.");
                InfoLog($"Actuator {actuator.NodeID} removed successfully.");
            }
            sensors.Remove(selectedSensor);
            Console.WriteLine($"Sensor {selectedSensor.NodeID} removed successfully.");
            InfoLog($"Sensor {selectedSensor.NodeID} removed successfully.");
        }

        // method to reset sensor readings
        private void ResetSensor()
        {
            Sensor selectedSensor = PickSensor();
            if (selectedSensor == null)
            {
                return; // No sensors available
            }
            ResetSensorReadings(selectedSensor);
            Console.WriteLine($"Sensor readings reset for {selectedSensor.NodeID}.");
            InfoLog($"Sensor readings reset for {selectedSensor.NodeID}.");

            Actuator actuator = FindAcutator(selectedSensor);
            if (actuator != null)
            {
                SwitchOffActuator(actuator);
                Console.WriteLine($"{actuator.NodeID} is switched Off");
                InfoLog($"{actuator.NodeID} is switched Off");
            }
        }

        // method to view sensor actuator pairs
        private void ViewSensors()
        {
            Console.WriteLine("--- Sensor-Actuator Pairs ---");
            InfoLog("Viewed all sensor-actuator pairs");

            if (sensors.Count == 0)
            {
                Console.WriteLine("No sensor-actuator pairs added yet.");
                return;
            }

            foreach (Sensor sensor in sensors)
            {
                Console.WriteLine($"{sensor.NodeID} (current: {sensor.CurrentValue})");

                Actuator actuator = FindAcutator(sensor);
                if (actuator != null)
                {
                    string state;
                    if (actuator.IsActive)
                    {
                        state = "ON";
                    }
                    else
                    {
                        state = "OFF";
                    }
                    Console.WriteLine($"{actuator.NodeID} is {state}");
                }
                Console.WriteLine();
            }
        }

        // method to search log history
        private void SearchLogHistory()
        {
            Console.WriteLine("Type in a keyword:");
            string keyword = (Console.ReadLine() ?? "").Trim().ToLower();

            if (keyword.Length == 0)
            {
                Console.WriteLine("Please type what keyword you are searching for.");
                return;
            }
            SearchKeywordInLog(keyword);
        }

        // method to become admin
        private bool BecomeAdmin()
        {
            Console.WriteLine("Enter admin code ");
            string code = Console.ReadLine() ?? "";

            if (GiveAdminPrivileges(code))
            {
                Console.WriteLine("You have been granted admin access. Please log in again.");
                InfoLog("User granted admin privileges.");
                return true;
            }
            Console.WriteLine("Incorrect code, or admin access has not been set up.");
            WarningLog("User failed to gain admin privileges");
            return false;
        }

        // method to pick a sensor
        private Sensor PickSensor()
        {
            if (sensors.Count == 0)
            {
                Console.WriteLine("No sensors available.");
                return null;
            }
            Console.WriteLine("Available Sensors:");
            for (int i = 0; i < sensors.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {sensors[i].NodeID} (current: {sensors[i].CurrentValue})");
            }
            int choice = ReadChoice("Select a sensor: ", 1, sensors.Count);
            return sensors[choice - 1];
        }

        // method to find actuator
        private Actuator FindAcutator(Sensor sensor)
        {
            foreach (Actuator actuator in actuators)
            {
                if (actuator.SensorNodeID == sensor.NodeID)
                {
                    return actuator;
                }
            }
            return null; // No matching actuator found)
        }
    }
}
