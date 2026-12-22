using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineVerse.EntityLayer.Entities
{
    public class Genre
    {
        public int GenreId { get; set; }
        public string GenreTitle { get; set; }
        public string GenreIcon { get; set; }
        public bool GenreStatus { get; set; }
        public List<Movie> Movies { get; set; }
    }
}
