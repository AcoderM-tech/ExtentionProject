using System;

namespace ExtentionProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
                ExtentionMonitor monitor = new ExtentionMonitor();
                monitor.StartMonitoring();
                Console.WriteLine("[*] Kuzatuv boshlandi...");
                Console.WriteLine("[*] To'xtatish uchun Enter tugmasini bosing...");
                Console.ReadLine();
                monitor.StopMonitoring();

        }    
    }
}
