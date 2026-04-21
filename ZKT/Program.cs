using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Cryptography;
using ZKT;

/// <summary>
/// sampath dissanayake 
/// </summary>
public class FingerprintReader
{
    private readonly IZKEM _objCZKEM;

    public FingerprintReader(IZKEM? objCZKEM = null)
    {
        _objCZKEM = objCZKEM ?? new ZKEMWrapper();
    }

    public class Logs
    {
        public int EntryNumber { get; set; }
        public uint EnrollNumber { get; set; }
        public int VerifyMode { get; set; }
        public int InOutMode { get; set; }
        public DateTime LogTime { get; set; }
    }

    public bool ConnectToDevice(string ipAddress, int port)
    {
        if (!_objCZKEM.Connect_Net(ipAddress, port))
        {
            return false;
        }
        return true;
    }

    public List<Logs> FetchLogs(int machineNumber)
    {
        var logs = new List<Logs>();
        if (!_objCZKEM.ReadAllGLogData(machineNumber))
        {
            throw new Exception("Failed to read logs from the device.");
        }

        string enrollNumber = string.Empty;
        int verifyMode = 0;
        int inOutMode = 0;
        int year = 0;
        int month = 0;
        int day = 0;
        int hour = 0;
        int minute = 0;
        int second = 0;
        int workCode = 0;

        while (_objCZKEM.SSR_GetGeneralLogData(
            machineNumber,
            ref enrollNumber,
            ref verifyMode,
            ref inOutMode,
            ref year,
            ref month,
            ref day,
            ref hour,
            ref minute,
            ref second,
            ref workCode))
        {
            if (!uint.TryParse(enrollNumber, out uint enrollNumberUInt))
            {
                continue;  // Skip invalid enroll number
            }

            logs.Add(new Logs
            {
                EnrollNumber = enrollNumberUInt,
                VerifyMode = verifyMode,
                InOutMode = inOutMode,
                LogTime = new DateTime(year, month, day, hour, minute, second),
            });
        }

        return logs;
    }
}

static class Program
{
    private static FingerprintReader _fingerprintReader = new FingerprintReader();
    private static bool _isConnected = false;

    static void Main()
    {
        while (true)
        {
            DisplayMenu();
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ConnectToDevice();
                    break;
                case "2":
                    FetchAndDisplayLogs();
                    break;
                case "3":
                    Console.WriteLine("Exiting application...");
                    return;
                default:
                    Console.WriteLine("Invalid option. Please try again.\n");
                    break;
            }
        }
    }

    static void DisplayMenu()
    {
        Console.WriteLine("\n===== Fingerprint Reader Menu =====");
        Console.WriteLine("1. Connect to Device");
        Console.WriteLine("2. Fetch Logs");
        Console.WriteLine("3. Exit");
        Console.WriteLine("====================================");
        Console.Write("Please select an option (1-3): ");
    }

    static void ConnectToDevice()
    {
        Console.Write("Enter device IP address: ");
        string ipAddress = Console.ReadLine();

        Console.Write("Enter device port (default 4370): ");
        if (!int.TryParse(Console.ReadLine(), out int port))
        {
            port = 4370;  // Default ZK port
        }

        Console.Write("Enter machine number: ");
        if (!int.TryParse(Console.ReadLine(), out int machineNumber))
        {
            Console.WriteLine("✗ Invalid machine number.\n");
            return;
        }

        Console.WriteLine("\nAttempting to connect...");

        if (_fingerprintReader.ConnectToDevice(ipAddress, port))
        {
            _isConnected = true;
            Console.WriteLine("✓ Successfully connected to device!");
            Console.WriteLine($"Machine Number: {machineNumber}");
            Console.WriteLine($"Device IP: {ipAddress}:{port}\n");
        }
        else
        {
            _isConnected = false;
            Console.WriteLine("✗ Failed to connect to device. Please check the IP address and port.\n");
        }
    }

    static void FetchAndDisplayLogs()
    {
        if (!_isConnected)
        {
            Console.WriteLine("✗ Error: Device is not connected. Please connect first using option 1.\n");
            return;
        }

        try
        {
            Console.Write("Enter machine number: ");
            if (!int.TryParse(Console.ReadLine(), out int machineNumber))
            {
                Console.WriteLine("✗ Invalid machine number.\n");
                return;
            }

            Console.WriteLine("\nFetching logs...");
            List<FingerprintReader.Logs> logs = _fingerprintReader.FetchLogs(machineNumber);

            if (logs.Count == 0)
            {
                Console.WriteLine("No logs found.\n");
                return;
            }

            Console.WriteLine($"\n✓ Retrieved {logs.Count} log entries:\n");
            Console.WriteLine("{0,-15} {1,-15} {2,-15} {3,-15} {4,-20}",
                "Enroll Number", "Verify Mode", "InOut Mode", "Work Code", "Log Time");
            Console.WriteLine(new string('-', 90));

            foreach (var log in logs)
            {
                Console.WriteLine("{0,-15} {1,-15} {2,-15} {3,-15} {4,-20}",
                    log.EnrollNumber,
                    log.VerifyMode,
                    log.InOutMode,
                    "N/A",
                    log.LogTime.ToString("yyyy-MM-dd HH:mm:ss"));
            }

            Console.WriteLine();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✗ Error fetching logs: {ex.Message}\n");
        }
    }
}