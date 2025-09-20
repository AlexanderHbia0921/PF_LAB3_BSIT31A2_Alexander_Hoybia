using System.ComponentModel.DataAnnotations;

namespace PF_LAB3_BSIT31A2_Alexander_Hoybia.Models
{
    public class Card
    {
        public int Id { get; set; }
        
        [Display(Name = "Card Number")]
        public int CardNumber { get; set; }
        
        public string Name { get; set; }
        
        public string Type { get; set; }
        
        public string Rarity { get; set; }
        
        [Display(Name = "Character Image")]
        public string CharacterImage { get; set; } // store image URL/path
        
        public string Description { get; set; }
        
        [Display(Name = "Effect Description")]
        public string Effect { get; set; }
        
        [Display(Name = "Usage Limit")]
        public string UsageLimit { get; set; }
    }
}
