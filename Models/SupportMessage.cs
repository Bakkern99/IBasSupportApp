using System.ComponentModel.DataAnnotations;

namespace IBasSupportApp.Models
{
    public class SupportMessage
    {
        public string id { get; set; } = Guid.NewGuid().ToString();
        
        [Required(ErrorMessage = "Navn er påkrævet")]
        public string name { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Email er påkrævet")]
        [EmailAddress(ErrorMessage = "Ugyldig email adresse")]
        public string email { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Telefon er påkrævet")]
        public string phone { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Kategori er påkrævet")]
        public string category { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Beskrivelse er påkrævet")]
        public string description { get; set; } = string.Empty;
        
        public DateTime createdAt { get; set; } = DateTime.UtcNow;
    }
}