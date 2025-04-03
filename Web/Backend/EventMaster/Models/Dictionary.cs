using System.ComponentModel.DataAnnotations;

namespace EventMaster.Models
{
    /// <summary>
    /// Represents a dictionary entry for localization.
    /// </summary>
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

        /// <summary>
        /// Constructor for the Dictionary class.
        /// </summary>
        /// <param name="key">The key for the dictionary entry.</param>
        /// <param name="hu">The Hungarian translation.</param>
        /// <param name="en">English translation.</param>
        /// <param name="de">German translation.</param>
        /// <param name="it">Italian translation.</param>
        /// <param name="cz">Czech translation.</param>
        /// <param name="ru">Russian translation.</param>
        /// <param name="jp">Japanese translation.</param>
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
