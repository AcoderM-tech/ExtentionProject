using dc_event_consumer;
using dc_event_consumer.Models;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;

namespace ExtentionProject
{
    class ExtentionMonitor : IDisposable
    {
        private static readonly HashSet<string> ManifestPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private static readonly object _lock = new object();
        static private bool _disposed;

        public void StartMonitoring()
        {
            EventBindings.FileIO += OnExtensionEvent;
            EventConsumer.Start();
        }
        private static void OnExtensionEvent(FileIOTraceData d)
        {
            if (d.OperationType == "CREATE" && IsExtensionDir(d.FileName) && IsManifestFile(d.FileName))
            {
                lock (_lock)
                {
                    if (d.DesiredAccesses == "0x00000080" && ManifestPaths.Add(d.FileName))
                    {
                        CheckVpnExtention(d);
                    }
                    else if (d.DesiredAccesses == "0x00010080")
                    {
                        ManifestPaths.Remove(d.FileName);
                        string extensionDir = Path.GetDirectoryName(Path.GetDirectoryName(d.FileName));
                        Log($"[DELETE EXTENTION] ({DateTime.Now:HH:mm:ss}) {extensionDir}", ConsoleColor.Red);
                    }
                }
            }
        }
        private static void CheckVpnExtention(FileIOTraceData d)
        {
            int score = 0;
            try
            {
                string text = File.ReadAllText(d.FileName);
                JObject obj = JObject.Parse(text);

                if (obj.TryGetValue("permissions", StringComparison.OrdinalIgnoreCase, out JToken qiymat) && qiymat is JArray ruxsatlar)
                {
                    foreach (var ruxsat in ruxsatlar)
                    {
                        if (string.Equals(ruxsat?.ToString(), "proxy", StringComparison.OrdinalIgnoreCase))
                        {
                            score += 3;
                            if (text.IndexOf("vpn", StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                score += 2;
                            }
                            break;
                        }
                    }
                }

                string extensionDir = Path.GetDirectoryName(Path.GetDirectoryName(d.FileName));

                if (score > 0 && score <= 3)
                {
                    Log($"[VPN ANIQLANDI] ({DateTime.Now:HH:mm:ss}) Ball: {score}/5 | {extensionDir}", ConsoleColor.Yellow);
                }
                else if (score > 3)
                {
                    Log($"[VPN ANIQLANDI] ({DateTime.Now:HH:mm:ss}) Ball: {score}/5 | {extensionDir}", ConsoleColor.Red);
                }
            }
            catch (IOException)
            {
                Log("[ERROR] manifest.json faylini o'qishda xatolik yuz berdi, fayl boshqa dastur tomonidan ishlatilmoqda.", ConsoleColor.Red);
            }
        }

        private static bool IsManifestFile(string path)
        {
            return path.EndsWith("manifest.json", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsExtensionDir(string path)
        {
            if (path.IndexOf("\\Extensions\\", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }
            return false;
        }

        private static void Log(string message, ConsoleColor color = ConsoleColor.Gray)
        {
                Console.ForegroundColor = color;
                Console.WriteLine(message);
                Console.ResetColor();
        }
        public void StopMonitoring()
        {
            Dispose();
        }
        public  void Dispose()
        {
            if (_disposed) return;

            EventBindings.FileIO -= OnExtensionEvent;
            EventConsumer.Stop();
            ManifestPaths.Clear();

            _disposed = true;
        }
    }   
}