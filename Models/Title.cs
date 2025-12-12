using System;
using System.ComponentModel.DataAnnotations;

namespace BookedAndBusy.Models
{
    public class Title
    {
        public int TitleId { get; set; }

        [Required]
        [StringLength(200)]
        [Display(Name = "Book Title")]
        public string BookName { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Publication Date")]
        public DateTime? PublicationDate { get; set; }

        [Range(1, 10000)]
        [Display(Name = "Page Count")]
        public int PageCount { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "ISBN")]
        public string ISBN { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Reading Status")]
        public ReadingStatus ReadingStatus { get; set; }

        [Range(1, 5)]
        [Display(Name = "Rating (1-5)")]
        public int? Rating { get; set; }

        [StringLength(2000)]
        public string? Review { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Completion Date")]
        public DateTime? CompletionDate { get; set; }

        [Required]
        [Display(Name = "Author")]
        public int AuthorId { get; set; }
        public Author? Author { get; set; }
    }
}