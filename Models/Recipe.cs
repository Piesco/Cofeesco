using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Madd.Models
{
    public class Recipe
    {
        public int IdRecipe { get; set; }
        public string Code { get; set; } =string.Empty;
        public string? Name { get; set; }
        public string? Type { get; set; }
        public int? IdItemA { get; set; }
        public int? IdItemB { get; set; }
        public int? IdItemC { get; set; }
        public int? IdItemD { get; set; }
        public double? QtyItemA { get; set; }
        public double? QtyItemB { get;  set; }
        public double? QtyItemC { get;  set; }
        public double? QtyItemD { get; set; }
        public String? RecipeInstruction { get; set; }
        public String? SavingIntruction { get; set; }
        public DateTime? LastUpdate { get; set; }
        public string? IsDeleted { get; set; }
    }
}
