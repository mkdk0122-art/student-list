using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace StudentApi.Models
{
    public class Country
    {
        public int CountryId { get; set; }
        public string CountryName { get; set; }
        public string CountryCode { get; set; }
        public virtual ICollection<State> States { get; set; }
    }
}
