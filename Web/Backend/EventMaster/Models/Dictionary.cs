using System.ComponentModel.DataAnnotations;

namespace EventMaster.Models
{
    public class Dictionary
    {
        [Key]
        public int Id { get; set; }
        public string Hu { get; set; }
        public string En { get; set; }
        public string De { get; set; }
        public string It { get; set; }
        public string Cz { get; set; }
        public string Ru { get; set; }
        public string Jp { get; set; }
    }

}
