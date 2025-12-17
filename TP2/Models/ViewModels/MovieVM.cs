using Microsoft.AspNetCore.Http;

namespace TP2.Models
{
    public class MovieVM
    {
        public Movie movie { get; set; }

        public IFormFile photo { get; set; }
    }
}