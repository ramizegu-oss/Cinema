using Calass_work.Base;
using Calass_work.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calass_work.Data
{
    internal class AppDbContext
    {
        public Movie[] Movies()
        {
            Movie[] MovArr = [];
            Movie mov1 = new();
            mov1.Name = "Spider Man";
            mov1.Genre = "Actoin";
            mov1.Duration = 1.20;
            mov1.Id = 1544;
            mov1.Price = 20;
            mov1.Rating = 4.5;

            Movie mov2 = new();
            mov2.Name = "The Shawshank Redemption";
            mov2.Genre = "Darama";
            mov2.Id = 3656;
            mov2.Duration = 2;
            mov2.Price = 15;
            mov2.Rating = 3.2;


            Movie mov3 = new();
            mov3.Name = "The Godfather";
            mov3.Genre = "Crime";
            mov3.Id = 9874;
            mov3.Duration = 1.40;
            mov3.Price = 35;
            mov3.Rating = 5;

            Movie mov4 = new();
            mov4.Name = "Parasite";
            mov4.Genre = "Thriller";
            mov4.Id = 8555;
            mov4.Duration = 3.30;
            mov4.Price = 60;
            mov4.Rating = 4.6;

            Movie mov5 = new();
            mov5.Name = "The Matrix";
            mov5.Genre = "Sci-Fi";
            mov5.Id = 1232;
            mov5.Duration = 1.20;
            mov5.Price = 10.20;
            mov5.Rating = 2.3;

            return MovArr = [mov1, mov2, mov3, mov4, mov5];
        }
        public Cinema[] Cinemas()
        {
            Cinema cinema1 = new();
            cinema1.Name = "Name";
            cinema1.City = "Baku";
            cinema1.TicketCapacity = 20;
            cinema1.TicketsSold = 15;
            cinema1.Id = 125;

            Cinema cinema2 = new();
            cinema2.Name = "Name2";
            cinema2.City = "Ganjlik";
            cinema2.TicketCapacity = 40;
            cinema2.TicketsSold = 26;
            cinema2.Id = 336;

            Cinema cinema3 = new();
            cinema3.Name = "Name3";
            cinema3.City = "28 May";
            cinema3.TicketCapacity = 31;
            cinema3.TicketsSold = 16;
            cinema3.Id = 457;

            Cinema cinema4 = new();
            cinema4.Name = "Name4";
            cinema4.City = "Nizami";
            cinema4.TicketCapacity = 10;
            cinema4.TicketsSold = 10;
            cinema4.Id = 201;

            Cinema cinema5 = new();
            cinema5.Name = "Name5";
            cinema5.City = "Ag Seher";
            cinema5.TicketCapacity = 35;
            cinema5.TicketsSold = 30;
            cinema5.Id = 566;

            Cinema[] cinemas = [cinema1, cinema2, cinema3, cinema4, cinema5];
            return cinemas;



        }
    }
}
