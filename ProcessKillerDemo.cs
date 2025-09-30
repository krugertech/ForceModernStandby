using System;
using ForceModernStandby;

namespace ForceModernStandby
{
    /// <summary>
    /// Demonstration and testing utilities for the ProcessKiller functionality.
    /// </summary>
    public static class ProcessKillerDemo
    {
        /// <summary>
        /// Demonstrates the process killing functionality without actually entering sleep mode.
        /// This is useful for testing which processes would be killed.
        /// </summary>
        public static void TestProcessKilling()
        {
            Console.WriteLine("=== ProcessKiller Demo ===");
            Console.WriteLine();

            // Show what processes are currently running that match our target list
            Console.WriteLine("Checking for target processes...");
            var targetProcesses = ProcessKiller.ListTargetProcesses();
            
            if (targetProcesses.Count > 0)
            {
                Console.WriteLine("Found the following target processes:");
                foreach (var (name, processId) in targetProcesses)
                {
                    Console.WriteLine($"  - {name} (PID: {processId})");
                }
                Console.WriteLine();

                Console.WriteLine("Do you want to kill these processes? (y/N): ");
                var response = Console.ReadLine();
                
                if (string.Equals(response?.Trim(), "y", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(response?.Trim(), "yes", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Killing target processes...");
                    int killed = ProcessKiller.KillDefaultProcesses();
                    Console.WriteLine($"Operation complete. {killed} processes were killed.");
                }
                else
                {
                    Console.WriteLine("Process killing cancelled.");
                }
            }
            else
            {
                Console.WriteLine("No target processes found running.");
            }
            
            Console.WriteLine();
            Console.WriteLine("=== Demo Complete ===");
        }

        /// <summary>
        /// Tests killing specific processes by name.
        /// </summary>
        /// <param name="processNames">Array of process names to kill.</param>
        public static void TestKillSpecificProcesses(params string[] processNames)
        {
            if (processNames == null || processNames.Length == 0)
            {
                Console.WriteLine("No process names provided.");
                return;
            }

            Console.WriteLine($"=== Testing Kill of Specific Processes ===");
            Console.WriteLine($"Target processes: {string.Join(", ", processNames)}");
            Console.WriteLine();

            // Check which of these processes are running
            var runningTargets = ProcessKiller.ListTargetProcesses(processNames);
            
            if (runningTargets.Count > 0)
            {
                Console.WriteLine("Found the following processes:");
                foreach (var (name, processId) in runningTargets)
                {
                    Console.WriteLine($"  - {name} (PID: {processId})");
                }

                Console.WriteLine("Killing these processes...");
                int killed = ProcessKiller.KillProcesses(processNames);
                Console.WriteLine($"Successfully killed {killed} processes.");
            }
            else
            {
                Console.WriteLine("None of the specified processes are currently running.");
            }
            
            Console.WriteLine("=== Test Complete ===");
        }

        /// <summary>
        /// Shows all currently running processes that match the default target list.
        /// </summary>
        public static void ShowTargetProcesses()
        {
            Console.WriteLine("=== Current Target Processes ===");
            
            var processes = ProcessKiller.ListTargetProcesses();
            if (processes.Count > 0)
            {
                Console.WriteLine("The following target processes are currently running:");
                foreach (var (name, processId) in processes)
                {
                    Console.WriteLine($"  - {name} (PID: {processId})");
                }
            }
            else
            {
                Console.WriteLine("No target processes are currently running.");
            }
            
            Console.WriteLine("=== End List ===");
        }
    }
}