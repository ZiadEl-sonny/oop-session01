using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session01
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region question6 practical


                // Create DeliveryCenter

                DeliveryCenter center = new DeliveryCenter();

                // Read Three Shipments

                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine($"\n--- Enter Shipment {i + 1} Data ---");

                    Console.Write("TrackingCode: ");
                    string trackingCode = ReadNonEmptyString();

                    Console.Write("Description: ");
                    string description = ReadNonEmptyString();

                    Console.Write("Weight: ");
                    double weight = ReadPositiveDouble();

                    Console.Write("DeliveryFee: ");
                    decimal deliveryFee = ReadPositiveDecimal();

                    Console.Write("City: ");
                    string city = ReadNonEmptyString();

                    Console.Write("Street: ");
                    string street = ReadNonEmptyString();

                    Console.Write("Building Number: ");
                    int buildingNumber = ReadInteger();

                    DeliveryAddress address =
                        new DeliveryAddress(city, street, buildingNumber);

                    Shipment shipment = new Shipment(
                        trackingCode,
                        description,
                        weight,
                        deliveryFee,
                        address
                    );

                    if (center.AddShipment(shipment))
                        Console.WriteLine("Shipment added successfully.");
                    else
                        Console.WriteLine("Delivery Center is full.");
                }

                // Print All Shipments Using Integer Indexer

                Console.WriteLine("\n--- All Shipments ---");

                for (int i = 0; i < 3; i++)
                {
                    Shipment? shipment = center[i];

                    if (shipment != null)
                    {
                        shipment.PrintShipment();
                        Console.WriteLine();
                    }
                }

                // Search Using String Indexer

                Console.Write("\nEnter a tracking code to search: ");

                string searchCode = ReadNonEmptyString();

                Shipment? foundShipment = center[searchCode];

                if (foundShipment != null)
                {
                    Console.WriteLine(
                        $"Shipment found: {foundShipment.TrackingCode} - " +
                        $"{foundShipment.Description}"
                    );
                }
                else
                {
                    Console.WriteLine("Shipment not found.");
                }

                // Struct Copy Test

                Console.WriteLine("\n--- Struct Copy Test ---");

                DeliveryAddress originalAddress =
                    new DeliveryAddress("Cairo", "Tahrir Street", 15);

                DeliveryAddress copiedAddress = originalAddress;

                copiedAddress.Street = "Makram Ebeid Street";
                copiedAddress.BuildingNumber = 20;

                Console.WriteLine(
                    $"Original Address: {originalAddress.GetFullAddress()}"
                );

                Console.WriteLine(
                    $"Copied Address: {copiedAddress.GetFullAddress()}"
                );
            }

            // Input Validation Methods

            static string ReadNonEmptyString()
            {
                string input;

                do
                {
                    input = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(input))
                        Console.Write("Value cannot be empty. Try again: ");

                } while (string.IsNullOrWhiteSpace(input));

                return input;
            }

            static double ReadPositiveDouble()
            {
                double value;

                while (!double.TryParse(Console.ReadLine(), NumberStyles.Float, CultureInfo.InvariantCulture, out value) || value <= 0)
                {
                    Console.Write("Enter a number greater than 0: ");
                }

                return value;
            }

            static decimal ReadPositiveDecimal()
            {
                decimal value;

                while (!decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.InvariantCulture, out value) || value <= 0)
                {
                    Console.Write("Enter a number greater than 0: ");
                }

                return value;
            }

            static int ReadInteger()
            {
                int value;

                while (!int.TryParse(Console.ReadLine(), out value))
                {
                    Console.Write("Enter a valid integer: ");
                }

                return value;
            }
        }
            #endregion
    }

