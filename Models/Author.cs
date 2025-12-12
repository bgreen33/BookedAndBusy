using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Components.Web;

namespace BookedAndBusy.Models
{
    public class Author
    {
        public int AuthorId { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Range(10, 120, ErrorMessage = "Age must be between 10 and 120")]
        public int? Age { get; set; }

        [StringLength(50)]
        public string? Nationality { get; set; }

        [Display(Name = "Books")]
        public ICollection<Title> Titles { get; set; } = new List<Title>();

        [Display(Name = "Author")]
        public string FullName => $"{FirstName} {LastName}";
    }
}