using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace ForceModernStandby
{
    /// <summary>
    /// Provides methods to kill specific processes before entering sleep mode.
    /// </summary>
    public static class ProcessKiller
    {
        /// <summary>
        /// Default list of problematic processes that should be killed before sleep.
        /// These are known to interfere with modern standby.
        /// </summary>
        private static readonly HashSet<string> DefaultProcessesToKill = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "MoUsoCoreWorker.exe",
            "MoNotificationUx.exe"
        };

        /// <summary>
        /// Kills all processes from the default list.
        /// </summary>
        /// <returns>The number of processes that were successfully killed.</returns>
        public static int KillDefaultProcesses()
        {
            return KillProcesses(DefaultProcessesToKill);
        }

        /// <summary>
        /// Kills processes by their executable names.
        /// </summary>
        /// <param name="processNames">Collection of process names to kill (with or without .exe extension).</param>
        /// <returns>The number of processes that were successfully killed.</returns>
        public static int KillProcesses(IEnumerable<string> processNames)
        {
            if (processNames == null)
                throw new ArgumentNullException(nameof(processNames));

            int killedCount = 0;
            var normalizedNames = processNames.Select(NormalizeProcessName).ToHashSet(StringComparer.OrdinalIgnoreCase);

            try
            {
                // Get all running processes
                var processes = Process.GetProcesses();

                foreach (var process in processes)
                {
                    try
                    {
                        // Check if this process should be killed
                        string? processFileName = GetProcessFileName(process);
                        if (!string.IsNullOrEmpty(processFileName) && normalizedNames.Contains(processFileName))
                        {
                            Console.WriteLine($"Killing process: {processFileName} (PID: {process.Id})");
                            
                            // Try to kill the process gracefully first
                            if (!process.HasExited)
                            {
                                process.Kill();
                                killedCount++;
                                Console.WriteLine($"Successfully killed {processFileName}");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Some processes may not be accessible or may have already exited
                        Console.WriteLine($"Failed to kill process {process.ProcessName}: {ex.Message}");
                    }
                    finally
                    {
                        process?.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while enumerating processes: {ex.Message}");
            }

            if (killedCount > 0)
            {
                Console.WriteLine($"Total processes killed: {killedCount}");
            }
            else
            {
                Console.WriteLine("No target processes found to kill.");
            }

            return killedCount;
        }

        /// <summary>
        /// Kills a single process by name.
        /// </summary>
        /// <param name="processName">The name of the process to kill (with or without .exe extension).</param>
        /// <returns>The number of processes that were successfully killed.</returns>
        public static int KillProcess(string processName)
        {
            if (string.IsNullOrWhiteSpace(processName))
                throw new ArgumentException("Process name cannot be null or empty.", nameof(processName));

            return KillProcesses(new[] { processName });
        }

        /// <summary>
        /// Gets the executable file name for a process, handling potential access exceptions.
        /// </summary>
        /// <param name="process">The process to get the file name for.</param>
        /// <returns>The executable file name, or null if it cannot be determined.</returns>
        private static string? GetProcessFileName(Process process)
        {
            try
            {
                if (process.HasExited)
                    return null;

                // Try to get the main module file name
                var mainModule = process.MainModule;
                if (mainModule?.FileName != null)
                {
                    return System.IO.Path.GetFileName(mainModule.FileName);
                }
            }
            catch
            {
                // Access denied or other exceptions - fall back to process name
            }

            try
            {
                // Fallback to process name with .exe extension
                return NormalizeProcessName(process.ProcessName);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Normalizes a process name to ensure it has the .exe extension.
        /// </summary>
        /// <param name="processName">The process name to normalize.</param>
        /// <returns>The normalized process name with .exe extension.</returns>
        private static string NormalizeProcessName(string processName)
        {
            if (string.IsNullOrWhiteSpace(processName))
                return processName;

            // Remove any path information
            processName = System.IO.Path.GetFileName(processName);

            // Add .exe extension if not present
            if (!processName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
            {
                processName += ".exe";
            }

            return processName;
        }

        /// <summary>
        /// Checks if any of the target processes are currently running.
        /// </summary>
        /// <param name="processNames">Collection of process names to check for.</param>
        /// <returns>True if any of the specified processes are running, false otherwise.</returns>
        public static bool AnyTargetProcessesRunning(IEnumerable<string>? processNames = null)
        {
            processNames ??= DefaultProcessesToKill;
            var normalizedNames = processNames.Select(NormalizeProcessName).ToHashSet(StringComparer.OrdinalIgnoreCase);

            try
            {
                var processes = Process.GetProcesses();
                foreach (var process in processes)
                {
                    try
                    {
                        string? processFileName = GetProcessFileName(process);
                        if (!string.IsNullOrEmpty(processFileName) && normalizedNames.Contains(processFileName))
                        {
                            return true;
                        }
                    }
                    catch
                    {
                        // Ignore access exceptions
                    }
                    finally
                    {
                        process?.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while checking for target processes: {ex.Message}");
            }

            return false;
        }

        /// <summary>
        /// Lists all currently running processes that match the target list.
        /// </summary>
        /// <param name="processNames">Collection of process names to look for.</param>
        /// <returns>A list of process information for matching processes.</returns>
        public static List<(string Name, int ProcessId)> ListTargetProcesses(IEnumerable<string>? processNames = null)
        {
            processNames ??= DefaultProcessesToKill;
            var normalizedNames = processNames.Select(NormalizeProcessName).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var matchingProcesses = new List<(string Name, int ProcessId)>();

            try
            {
                var processes = Process.GetProcesses();
                foreach (var process in processes)
                {
                    try
                    {
                        string? processFileName = GetProcessFileName(process);
                        if (!string.IsNullOrEmpty(processFileName) && normalizedNames.Contains(processFileName))
                        {
                            matchingProcesses.Add((processFileName, process.Id));
                        }
                    }
                    catch
                    {
                        // Ignore access exceptions
                    }
                    finally
                    {
                        process?.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while listing target processes: {ex.Message}");
            }

            return matchingProcesses;
        }
    }
}