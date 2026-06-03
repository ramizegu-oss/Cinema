using Calass_work.Data;
using Calass_work.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calass_work.Controller
{
    internal class MovieController
    {
        private MovieServices _service = new();
        private AppDbContext _context = new();

        public void ShowAllMovies()
        {
            foreach (var item in _service.GetAllMovies())
            {
                Console.WriteLine(item);
            }
        }
        public void ShowByName(string input)
        {
            if (_service.GetByName(input).Length>0)
            {
                foreach (var item in _service.GetByName(input))
                {
                    string res = $"Name: {item.Name} Genre: {item.Genre} Rating: {item.Rating} Duration: {item.Duration} Price: ${item.Price} Id: {item.Id}";
                    Console.WriteLine(res);
                }
            }
            else
            {
                Console.WriteLine("movie not found");
            }


        }
        public void ShowById(int input)
        {
            Console.WriteLine(_service.GetById(input));
        }
        public void ShowCount()
        {
            Console.WriteLine(_service.GetCount());
        }
        public void ShowByTime()
        {
            foreach (var item in _service.GetMovieByTime())
            {
                string res = $"Name: {item.Name} Genre: {item.Genre} Rating: {item.Rating} Duration: {item.Duration} Price: ${item.Price} Id: {item.Id}";
                Console.WriteLine(res);
            }
        }
        public void ShowByPrice()
        {
            foreach (var item in _context.Movies())
            {
                if (item.Price == _service.GetMaxPrice())
                {
                   string res = $"Name: {item.Name} Genre: {item.Genre} Rating: {item.Rating} Duration: {item.Duration} Price: ${item.Price} Id: {item.Id}";
                   Console.WriteLine(res);
                }
            }
        }
        public void ShowByMinPrice()
        {
            foreach (var item in _service.GetByMinPrice())
            {
                foreach (var item1 in _context.Movies())
                {
                    if (item1.Price == item)
                    {
                        string res = $"Name: {item1.Name} Genre: {item1.Genre} Rating: {item1.Rating} Duration: {item1.Duration} Price: ${item1.Price} Id: {item1.Id}";
                        Console.WriteLine(res);
                    }
                }
            }
        }
    }
}
