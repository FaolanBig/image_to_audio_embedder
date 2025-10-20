using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;

namespace image_to_audio_embedder
{
    internal class ToLog
    {
        public static ConsoleColor ColorInf = ConsoleColor.White; 
        public static ConsoleColor ColorSuc = ConsoleColor.White; //success
        public static ConsoleColor ColorWar = ConsoleColor.White; //warning
        public static ConsoleColor ColorErr = ConsoleColor.White; 
        public static void EnableColors()
        {
            ColorInf = ConsoleColor.Blue;
            ColorSuc = ConsoleColor.Green; //success
            ColorWar = ConsoleColor.Yellow; //warning
            ColorErr = ConsoleColor.Red;
        }
        internal static void Inf(string output)
        {
            Console.ForegroundColor = ColorInf;
            Console.WriteLine("info: " + output);
            Console.ResetColor();
        }
        internal static void Inf(Exception ex)
        {
            string output = Convert.ToString(ex) ?? "string null or empty";
            Console.ForegroundColor = ColorInf;
            Console.WriteLine("info: " + output);
            Console.ResetColor();
        }
        internal static void Suc(string output)
        {
            Console.ForegroundColor = ColorSuc;
            Console.WriteLine("success: " + output);
            Console.ResetColor();
        }
        internal static void Suc(Exception ex)
        {
            string output = Convert.ToString(ex) ?? "string null or empty";
            Console.ForegroundColor = ColorSuc;
            Console.WriteLine("success: " + output);
            Console.ResetColor();
        }
        internal static void War(string output)
        {
            Console.ForegroundColor = ColorWar;
            Console.WriteLine("warning: " + output);
            Console.ResetColor();
        }
        internal static void War(Exception ex)
        {
            string output = Convert.ToString(ex) ?? "string null or empty";
            Console.ForegroundColor = ColorWar;
            Console.WriteLine("warning: " + output);
            Console.ResetColor();
        }
        internal static void Err(string output)
        {
            Console.ForegroundColor = ColorErr;
            Console.WriteLine("error: " + output);
            Console.ResetColor();
        }
        internal static void Err(Exception ex)
        {
            string output = Convert.ToString(ex) ?? "string null or empty";
            Console.ForegroundColor = ColorErr;
            Console.WriteLine("error: " + output);
            Console.ResetColor();
        }
        /*internal static void Output(string output, string level = "inf")
        {
            if (!String.IsNullOrEmpty(output))
            {
                switch (level)
                {
                    case "inf":
                        Console.ForegroundColor = ColorInf;
                        Console.WriteLine("info: " + output);
                        Console.ResetColor();
                        break;
                    case "Suc":
                        Console.ForegroundColor = ColorSuc;
                        Console.WriteLine("success: " + output);
                        Console.ResetColor();
                        break;
                    case "war":
                        Console.ForegroundColor = ColorWar;
                        Console.WriteLine("warning: " + output);
                        Console.ResetColor();
                        break;
                    case "err":
                        Console.ForegroundColor = ColorErr;
                        Console.WriteLine("error: " + output);
                        Console.ResetColor();
                        break;
                    default:
                        break;
                }
            }
            else
            {
                Console.ForegroundColor = ColorErr;
                Console.WriteLine("error: string null or empty");
                Console.ResetColor();
            }
        }*/
        /*internal static void Output(Exception ex, string level = "inf")
        {
            string output = Convert.ToString(ex);
            if (!String.IsNullOrEmpty(output))
            {
                switch (level)
                {
                    case "inf":
                        Console.ForegroundColor = ColorInf;
                        Console.WriteLine("info: " + output);
                        Console.ResetColor();
                        break;
                    case "Suc":
                        Console.ForegroundColor = ColorSuc;
                        Console.WriteLine("success: " + output);
                        Console.ResetColor();
                        break;
                    case "war":
                        Console.ForegroundColor = ColorWar;
                        Console.WriteLine("warning: " + output);
                        Console.ResetColor();
                        break;
                    case "err":
                        Console.ForegroundColor = ColorErr;
                        Console.WriteLine("error: " + output);
                        Console.ResetColor();
                        break;
                    default:
                        break;
                }
            }
            else
            {
                Console.ForegroundColor = ColorErr;
                Console.WriteLine("error: string null or empty");
                Console.ResetColor();
            }
        }*/
    }
}
