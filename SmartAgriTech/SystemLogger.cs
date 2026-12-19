using System;
using System.Collections.Generic;

namespace SmartAgriTech
{
    public class SystemLogger
    {
        private List<string> eventHistory;
        public List<string> GetLogs()
        {
            return eventHistory;
        }

        public SystemLogger()
        {
            eventHistory = new List<string>();
            
        }

        public void LogEvent(string message)
        {
            string logEntry= DateTime.Now + " - " + message;
            eventHistory.Add(logEntry);
        }

        public void PrintLogs()
        {
            Console.WriteLine("\n--- System Event History ---");
            foreach (string log in eventHistory)
            {
                Console.WriteLine(log);
            }
        }
        public void PrintWarnings()
        {
            Console.WriteLine("\n--- System Warnings ---");
            foreach (string warning in eventHistory)
            {
                if (warning.Contains("WARNING"))
                {
                    Console.WriteLine(warning);
                }
            }
        }
        public void SearchLogs(string keyword)
        {
            Console.WriteLine($"\n--- Search Results for '{keyword}' ---");
            foreach (string log in eventHistory)
            {
                if (log.ToLower().Contains(keyword.ToLower()))
                {
                    Console.WriteLine(log);
                }
            }
        }
        public void ClearLogs()
        {
            eventHistory.Clear();
            Console.WriteLine("System logs cleared.");
        }
    }
}