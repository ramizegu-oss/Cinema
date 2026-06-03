using Calass_work.Base;
using Calass_work.Data;
using Calass_work.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calass_work.Service
{
    internal class CinemaServices
    {
        private AppDbContext _context = new();

        public Cinema[] GetCinemas()
        {
            return _context.Cinemas();
        }
        public Cinema[] GetByCity(string input)
        {
            Cinema[] cinemasarr = [];

            foreach (var item in _context.Cinemas())
            {
                if (item.City.ToLower() == input.ToLower())
                {
                    Array.Resize(ref cinemasarr, cinemasarr.Length + 1);
                    cinemasarr[cinemasarr.Length - 1] = item;
                }
            }
            return cinemasarr;
        }
        public string GetById(int input)
        {
            

            foreach (var item in _context.Cinemas())
            {
                if (item.Id == input)
                {
                    return $"Name: {item.Name} City: {item.City} Ticket-Copacity: {item.TicketCapacity} Sold-Tickets: {item.TicketsSold} Id: {item.Id}";
                    
                }
            }
            return "cinema not exist";
            
        }
        public string[] GetByFreeSpace()
        {
            string[] arr = [];
            foreach (var item in _context.Cinemas())
            {

                Array.Resize(ref arr, arr.Length + 1);
                arr[arr.Length - 1] =  $"Name: {item.Name} City: {item.City} Free Space: {item.TicketCapacity - item.TicketsSold} Id: {item.Id}";

            }
            return arr;
        }
        public string[] GetByProcentFreeSpace()
        {
            string[] arr = [];
            foreach (var item in _context.Cinemas())
            {

                Array.Resize(ref arr, arr.Length + 1);
                arr[arr.Length - 1] = $"Name: {item.Name} City: {item.City} The hall is full: %{item.TicketsSold*100 / item.TicketCapacity} {item.TicketCapacity - item.TicketsSold} Id: {item.Id}";
                ;

            }
            return arr;
        }
        public Cinema[] GetFull()
        {
            Cinema[] cinemasarr = [];
            foreach (var item in _context.Cinemas())
            {
                if (item.TicketCapacity == item.TicketsSold)
                {
                    Array.Resize(ref cinemasarr, cinemasarr.Length + 1);
                    cinemasarr[cinemasarr.Length - 1] = item;
                }
            }
            return cinemasarr;
        }
        public int GetBestSeller()
        {
            int[] tickets = [];
            foreach (var item in _context.Cinemas())
            {
                Array.Resize(ref tickets, tickets.Length + 1);
                tickets[tickets.Length - 1] = item.TicketsSold;
            }
            Array.Sort(tickets);
            int maxcount = tickets[tickets.Length - 1];
            return maxcount;
        }
        public int GetOfMinCopacity()
        {
            int[] copacity = [];
            foreach (var item in _context.Cinemas())
            {
                Array.Resize(ref copacity, copacity.Length + 1);
                copacity[copacity.Length - 1] = item.TicketCapacity;
            }
            Array.Sort(copacity);
            return copacity[0];
            
        }
        public string[] GetAverageOccupancy()
        {
            var cinemas = _context.Cinemas().ToArray();

            string[] arr = new string[cinemas.Length];

            for (int i = 0; i < cinemas.Length; i++)
            {
                var item = cinemas[i];

                double occupancyPercent = 0;
                if (item.TicketCapacity > 0)
                {
                    occupancyPercent = ((double)item.TicketsSold / item.TicketCapacity) * 100;
                }


                int remainingSeats = item.TicketCapacity - item.TicketsSold;

                arr[i] = $"Name: {item.Name} City: {item.City} Average Occupancy: %{occupancyPercent:F1} Remaining Seats: {remainingSeats} Id: {item.Id}";
            }
            return arr;
        }

    }
}
