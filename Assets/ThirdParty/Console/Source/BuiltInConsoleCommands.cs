using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace CC.Console
{
    public static class BuiltInConsoleCommands
    {
        private static readonly Dictionary<string, ConsoleCommand> Commands = new();
        
        #region Register/Deregister Commands

        public static void AddCommand(string name, CommandHandler handler, string helpText)
        {
            name = name.Replace(" ", "_");

            var command = new ConsoleCommand(name, handler, helpText);

            if (!Commands.ContainsKey(name.ToLower()))
            {
                Commands.Add(name.ToLower(), command);
            }
            else
            {
                Commands[name] = command;
                Debug.LogWarning($"The command \"{ name }\" was registered but the command already existed, the older command has been overwritten");
            }
        }

        public static void RemoveCommand(string name)
        {
            if (Commands.ContainsKey(name.ToLower()))
            {
                Commands.Remove(name.ToLower());
            }
            else
            {
                Debug.LogWarning($"Trying to remove command \"{ name }\" but there is not registered command with that name");
            }
        }

        public static void RegisterCommands()
        {
            const BindingFlags methodFlags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                foreach (var type in assembly.GetTypes())
                {
                    foreach (var method in type.GetMethods(methodFlags))
                    {
                        var attribute = Attribute.GetCustomAttribute(method, typeof(RegisterCommandAttribute)) as
                            RegisterCommandAttribute;

                        if (attribute == null)
                        {
                            continue;
                        }

                        if (method.GetParameters().ToList().Find(t => t.ParameterType == typeof(string[])) != null)
                        {
                            var proc = (CommandHandler) method.CreateDelegate(typeof(CommandHandler));
                            AddCommand(attribute.Name, proc, attribute.Help);
                        }
                        else
                        {
                            Debug.LogWarning(
                                $"Cannot register command \"{attribute.Name}\" (method \"{method.Name}\" not contains string[] args parameter)");
                        }
                    }
                }
            }
        }

        public static void AddBuiltInCommands()
        {
#if SCRIPT_DEBUG
            // Console Commands
            AddCommand("Console.Log", ConsoleLog, "Logs a message to the console");
            AddCommand("Console.LogWarning", ConsoleLogWarning, "Logs a warning to the console");
            AddCommand("Console.LogError", ConsoleLogError, "Logs an error to the console");
            AddCommand("Console.Close", CloseConsole, "Closes the console window");
            AddCommand("Clear", ClearConsole, "Clear the view of all logs");
            AddCommand("Help", PrintHelp, "Shows the help text of all available commands and groups");
            
            // Unity Commands
            AddCommand("Debug.Log", DebugLog, "Log a message to the Unity console");
            AddCommand("Debug.LogWarning", DebugLogWarning, "Log a warning message to the Unity console");
            AddCommand("Debug.LogError", DebugLogError, "Log an error message to the Unity console");
            AddCommand("Debug.LogException", DebugLogException, "Log an exception to the Unit console");
            AddCommand("Debug.Break", DebugBreak, "Pause the editor");
            AddCommand("Quit", ApplicationQuit, "Stops the editor playing or quits a standalone build");
#else
            // Console Commands
            AddCommand("Console.Log", ConsoleLog, "Logs a message to the console");
            AddCommand("Console.LogWarning", ConsoleLogWarning, "Logs a warning to the console");
            AddCommand("Console.LogError", ConsoleLogError, "Logs an error to the console");
            AddCommand("Console.Close", CloseConsole, "Closes the console window");
            AddCommand("Clear", ClearConsole, "Clear the view of all logs");
            AddCommand("Help", PrintHelp, "Shows the help text of all available commands and groups");
#endif
        }

        #endregion

        public static void ExecuteCommand(string name, string[] args)
        {
            if (Commands.ContainsKey(name.ToLower()))
            {
                Commands[name.ToLower()].Handler(args);
            }
            else
            {
                Console.LogError($"Command \"{name}\" not found");
            }
        }

        #region Default Commands

        private static void ConsoleLog(string[] args) => Console.Log(CombineArgs(args));
        private static void ConsoleLogWarning(string[] args) => Console.LogWarning(CombineArgs(args));
        private static void ConsoleLogError(string[] args) => Console.LogError(CombineArgs(args));
        private static void ClearConsole(string[] args) => Console.ClearLog();
        private static void CloseConsole(string[] args) => Console.CloseConsole();

        private static void PrintHelp(string[] args)
        {
            var groupRegex = new Regex(@"^(\w+)\.\w+");
            var singleRegex = new Regex(@"^\w+$");
            
            switch (args.Length)
            {
                case 1 when args[0] == "all" || args[0] == "a":
                {
                    foreach (var command in Commands.Values.OrderBy(c => c.Name))
                    {
                        Console.Log($"<color=yellow>{command.Name}</color>: {command.HelpText}");
                    }
                    break;
                }
                case 1:
                {
                    var commandsInGroup = Commands.Values
                        .OrderBy(c => c.Name)
                        .Where(c => c.Name.ToLower().StartsWith(args[0]))
                        .ToList();

                    if (commandsInGroup.Count > 0)
                    {
                        foreach (var command in commandsInGroup)
                        {
                            Console.Log($"<color=yellow>{command.Name}</color>: {command.HelpText}");
                        }
                    }
                    else
                    {
                        Console.LogError($"Group <color=orange>\"{args[0]}\"</color> not found");
                    }
                    break;

                }
                default:
                {
                    var groups = new List<string>();
                    var single = new List<ConsoleCommand>();
                    
                    foreach (var command in Commands.Values.OrderBy(c => c.Name))
                    {
                        Match result;
                        if ((result = groupRegex.Match(command.Name)).Success)
                        {
                            if (groups.Contains(result.Groups[1].Value) == false)
                            {
                                groups.Add(result.Groups[1].Value);
                            }
                        }
                        else if ((result = singleRegex.Match(command.Name)).Success)
                        {
                            single.Add(Commands.Values.First(c => c.Name == result.Value));
                        }
                    }
                    
                    foreach (var name in groups)
                    {
                        Console.Log($"<color=orange>{name}</color>: <color=white>type <color=orange>\"Help {name}\"</color> to get help for this group</color>");
                    }

                    foreach (var command in single)
                    {
                        Console.Log($"<color=yellow>{command.Name}</color>: {command.HelpText}");
                    }
                    break;
                }
            }
        }
        
        private static void DebugLog(string[] args) => Debug.Log(CombineArgs(args));
        private static void DebugLogWarning(string[] args) => Debug.LogWarning(CombineArgs(args));
        private static void DebugLogError(string[] args) => Debug.LogError(CombineArgs(args));
        private static void DebugLogException(string[] args) => Debug.LogException(new Exception(CombineArgs(args)));
        private static void DebugBreak(string[] args) => Debug.Break();
        private static void ApplicationQuit(string[] args)
        {
            #if UNITY_EDITOR
                EditorApplication.isPlaying = false;
            #else
                Application.Quit();
            #endif
        }

        #endregion

        #region Helpers

        private static string CombineArgs(string[] args)
        {
            return string.Join(' ', args);
        }

        public static IEnumerable<ConsoleCommand> GetOrderedCommands()
        {
            return Commands.Values.OrderBy(c => c.Name).ToList();
        }

        #endregion
    }
}