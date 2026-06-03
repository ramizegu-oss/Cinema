using Calass_work.Base;
using Calass_work.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calass_work.Service
{
    internal class MovieServices
    {
        private AppDbContext _context = new();
        public string[] GetAllMovies()
        {
            string[] res = [];
            foreach (var item in _context.Movies())
            {
                Array.Resize(ref res, res.Length + 1);
                res[res.Length - 1] = $"Name: {item.Name} Genre: {item.Genre} Rating: {item.Rating} Duration: {item.Duration} Price: ${item.Price} Id: {item.Id}";
            }
            return res;
        }
        public Movie[] GetByName(string input)
        {
            Movie[] MoviesArr = [];
            foreach (var item in _context.Movies())
            {
                if (input.ToLower() == item.Name.ToLower())
                {
                    Array.Resize(ref MoviesArr, MoviesArr.Length + 1);
                    MoviesArr[MoviesArr.Length - 1] = item;
                }
                
            }
            return MoviesArr;
        }
        public string GetById(int input)
        {
            
            foreach (var item in _context.Movies())
            {
                
                if (input == item.Id)
                {
                    string res = $"Name: {item.Name} Genre: {item.Genre} Rating: {item.Rating} Duration: {item.Duration} Price: ${item.Price} Id: {item.Id}";
                    return res;
                }
                

            }
            return "Movie Not found";
        }
        public int GetCount()
        {
            return _context.Movies().Length;
        }
        public Movie[] GetMovieByTime()
        {
            Movie[] movies = [];
            foreach (var item in _context.Movies())
            {
                if (item.Duration > 2)
                {
                    Array.Resize(ref movies, movies.Length + 1);
                    movies[movies.Length - 1] = item;
                }
            }
            return movies;
        }
        public double GetMaxPrice()
        {
            double[] prices = [];
            double MaxPrice = 0;
            foreach (var item in _context.Movies())
            {
                Array.Resize(ref prices, prices.Length + 1);
                prices[prices.Length - 1] = item.Price;
            }
            for (int i = 0; i < prices.Length; i++)
            {
                for (int j = 1; j < prices.Length; j++)
                {
                    if (prices[i] > prices[j])
                    {
                        MaxPrice = prices[i];
                    }
                }
            }
            return MaxPrice;
        }
        public double[] GetByMinPrice()
        {
            double[] prices = [];

            foreach (var item in _context.Movies())
            {
                Array.Resize(ref prices, prices.Length + 1);
                prices[prices.Length - 1] = item.Price;
            }
            Array.Sort(prices);
            return prices;
        }

    }
}
