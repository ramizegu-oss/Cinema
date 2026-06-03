using Calass_work.Data;
using Calass_work.Service;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calass_work.Controller
{
    internal class CinemaController
    {
        private AppDbContext _context = new();
        private CinemaServices _service = new();
        public void ShowAll()
        {
            foreach (var item in _context.Cinemas())
            {
                string res = $"Name: {item.Name} City: {item.City} Ticket-Copacity: {item.TicketCapacity} Sold-Tickets: {item.TicketsSold} Id: {item.Id}";
                Console.WriteLine(res);
            }
        }
        public void ShowByCity(string input)
        {
            foreach (var item in _service.GetByCity(input))
            {
                string res = $"Name: {item.Name} City: {item.City} Ticket-Copacity: {item.TicketCapacity} Sold-Tickets: {item.TicketsSold} Id: {item.Id}";
                Console.WriteLine(res);
            }
        }
        public void ShowById(int input)
        {
            Console.WriteLine(_service.GetById(input));
        }
        public void ShowByFreeSpace()
        {
            foreach (var item in _service.GetByFreeSpace())
            {
                Console.WriteLine(item);
            }
        }
        public void ShowByProcentFreeSpace()
        {
            foreach (var item in _service.GetByProcentFreeSpace())
            {
                Console.WriteLine(item);
            }
        }
        public void ShowFull()
        {
            foreach (var item in _service.GetFull())
            {
                string res = $"Name: {item.Name} City: {item.City} Ticket-Copacity: {item.TicketCapacity} Sold-Tickets: {item.TicketsSold} Id: {item.Id}";
                Console.WriteLine(res);
            }
        }
        public void ShowBestSeller()
        {
            foreach (var item in _context.Cinemas())
            {
                if (item.TicketsSold == _service.GetBestSeller())
                {
                    string res = $"Name: {item.Name} City: {item.City} Ticket-Copacity: {item.TicketCapacity} Sold-Tickets: {item.TicketsSold} Id: {item.Id}";
                    Console.WriteLine(res);
                }
            }
        }
        public void ShowOfMinCopacity()
        {
            foreach (var item in _context.Cinemas())
            {
                if (item.TicketCapacity == _service.GetOfMinCopacity())
                {
                    string res = $"Name: {item.Name} City: {item.City} Ticket-Copacity: {item.TicketCapacity} Sold-Tickets: {item.TicketsSold} Id: {item.Id}";
                    Console.WriteLine(res);
                }
            }
        }
        public void ShowAverageOccupancy()
        {
            foreach (var item in _service.GetAverageOccupancy())
            {
                Console.WriteLine(item);
            }
        }
    }
}
