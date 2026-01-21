using Digimedia.Models.Base;
using Microsoft.Graph.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Digimedia.Models
{
    public class Project : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string? Image { get; set; }
        [NotMapped]
      public IFormFile Photo { get; set; }
    }
}
