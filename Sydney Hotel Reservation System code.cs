using System;
using System.Collections.Generic;
using System.Linq;

namespace SydneyHotel
{
    internal class Reservation
    {
        public string CustomerName { get; set; }
        public int NumberOfNights { get; set; }
        public bool HasRoomService { get; set; }
        public decimal TotalCost { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Reservation> reservations =
                new List<Reservation>();

            Console.WriteLine("==================================");
            Console.WriteLine("     WELCOME TO SYDNEY HOTEL");
            Console.WriteLine("==================================");

            bool continueEntering = true;

            while (continueEntering)
            {
                Console.WriteLine("\nEnter reservation details");
                Console.WriteLine("-------------------------");

                string customerName = ReadCustomerName();
                int numberOfNights = ReadNumberOfNights();
                bool hasRoomService = ReadRoomServiceChoice();

                decimal totalCost = CalculateTotalCost(
                    numberOfNights,
                    hasRoomService);

                Reservation newReservation = new Reservation
                {
                    CustomerName = customerName,
                    NumberOfNights = numberOfNights,
                    HasRoomService = hasRoomService,
                    TotalCost = totalCost
                };

                reservations.Add(newReservation);

                Console.WriteLine(
                    $"\nTotal price for {customerName}: {totalCost:C}");

                continueEntering = AskToContinue();
            }

            DisplayReservationSummary(reservations);

            Console.WriteLine("\nPress any key to close.");
            Console.ReadKey();
        }

        static string ReadCustomerName()
        {
            while (true)
            {
                Console.Write("Enter customer name: ");

                string customerName =
                    Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(customerName))
                {
                    return customerName;
                }

                Console.WriteLine(
                    "Customer name cannot be empty.");
            }
        }

        static int ReadNumberOfNights()
        {
            while (true)
            {
                Console.Write(
                    "Enter the number of nights (1-20): ");

                string input = Console.ReadLine();

                if (int.TryParse(input, out int numberOfNights) &&
                    numberOfNights >= 1 &&
                    numberOfNights <= 20)
                {
                    return numberOfNights;
                }

                Console.WriteLine(
                    "Invalid input. Enter a whole number between 1 and 20.");
            }
        }

        static bool ReadRoomServiceChoice()
        {
            while (true)
            {
                Console.Write(
                    "Would you like room service? (yes/no): ");

                string input =
                    Console.ReadLine()?.Trim().ToLower();

                if (input == "yes" || input == "y")
                {
                    return true;
                }

                if (input == "no" || input == "n")
                {
                    return false;
                }

                Console.WriteLine(
                    "Invalid input. Please enter yes or no.");
            }
        }

        static decimal CalculateTotalCost(
            int numberOfNights,
            bool hasRoomService)
        {
            decimal nightlyRate;

            if (numberOfNights <= 3)
            {
                nightlyRate = 100.00m;
            }
            else if (numberOfNights <= 10)
            {
                nightlyRate = 80.50m;
            }
            else
            {
                nightlyRate = 75.30m;
            }

            decimal totalCost =
                numberOfNights * nightlyRate;

            if (hasRoomService)
            {
                totalCost += totalCost * 0.10m;
            }

            // Give a 5% discount for stays longer than 10 nights
            if (numberOfNights > 10)
            {
                totalCost = totalCost * 0.95m;
            }

            return totalCost;
        }

        static bool AskToContinue()
        {
            while (true)
            {
                Console.Write(
                    "\nEnter another reservation? (yes/no): ");

                string input =
                    Console.ReadLine()?.Trim().ToLower();

                if (input == "yes" || input == "y")
                {
                    return true;
                }

                if (input == "no" ||
                    input == "n" ||
                    input == "q")
                {
                    return false;
                }

                Console.WriteLine(
                    "Invalid input. Please enter yes or no.");
            }
        }

        static void DisplayReservationSummary(
            List<Reservation> reservations)
        {
            Console.WriteLine("\n==================================");
            Console.WriteLine("        RESERVATION SUMMARY");
            Console.WriteLine("==================================");

            if (reservations.Count == 0)
            {
                Console.WriteLine(
                    "No reservations were entered.");
                return;
            }

            Console.WriteLine(
                $"{"Customer",-20}" +
                $"{"Nights",-10}" +
                $"{"Service",-12}" +
                $"{"Charge",12}");

            Console.WriteLine(new string('-', 54));

            foreach (Reservation reservation in reservations)
            {
                string service =
                    reservation.HasRoomService ? "Yes" : "No";

                Console.WriteLine(
                    $"{reservation.CustomerName,-20}" +
                    $"{reservation.NumberOfNights,-10}" +
                    $"{service,-12}" +
                    $"{reservation.TotalCost,12:C}");
            }

            Reservation highestReservation =
                reservations
                .OrderByDescending(r => r.TotalCost)
                .First();

            Reservation lowestReservation =
                reservations
                .OrderBy(r => r.TotalCost)
                .First();

            decimal totalRevenue =
                reservations.Sum(r => r.TotalCost);

            decimal averageCharge =
                reservations.Average(r => r.TotalCost);
            int totalNights =
    reservations.Sum(r => r.NumberOfNights);

            Console.WriteLine(new string('-', 54));

            Console.WriteLine(new string('-', 54));

            Console.WriteLine(
                $"\nTotal reservations: {reservations.Count}");
            Console.WriteLine(
                $"Total nights booked: {totalNights}");

            Console.WriteLine(
                $"Total hotel revenue: {totalRevenue:C}");

            Console.WriteLine(
                $"Average customer charge: {averageCharge:C}");

            Console.WriteLine(
                $"\nHighest-spending customer: " +
                $"{highestReservation.CustomerName} " +
                $"({highestReservation.TotalCost:C})");

            Console.WriteLine(
                $"Lowest-spending customer: " +
                $"{lowestReservation.CustomerName} " +
                $"({lowestReservation.TotalCost:C})");
        }
    }
}