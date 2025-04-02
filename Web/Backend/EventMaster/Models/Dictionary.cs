using System.ComponentModel.DataAnnotations;

namespace EventMaster.Models
{
    public class Dictionary
    {
        [Key]
        public int Id { get; set; }
        public string Key { get; set; }
        public string Hu { get; set; }
        public string En { get; set; }
        public string De { get; set; }
        public string It { get; set; }
        public string Cz { get; set; }
        public string Ru { get; set; }
        public string Jp { get; set; }

        public Dictionary(string key, string hu, string en, string de, string it, string cz, string ru, string jp)
        {
            Key = key;
            Hu = hu;
            En = en;
            De = de;
            It = it;
            Cz = cz;
            Ru = ru;
            Jp = jp;
        }
    }

}
