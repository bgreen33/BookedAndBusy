using BookedAndBusy.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Net.Http.Headers;

namespace BookedAndBusy.Data
{
    public class BookedAndBusyContext : DbContext
    {
        public BookedAndBusyContext(DbContextOptions<BookedAndBusyContext> options)
            : base(options)
        {
        }

        public DbSet<Author> Authors => Set<Author>();
        public DbSet<Title> Titles => Set<Title>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Authors
            modelBuilder.Entity<Author>().HasData(
                new Author { AuthorId = 1, FirstName = "Natalie", LastName = "Sue", Age = 30, Nationality = "Canadian" },
                new Author { AuthorId = 2, FirstName = "Jason", LastName = "Rekulak", Age = 45, Nationality = "American" },
                new Author { AuthorId = 3, FirstName = "Jessamine", LastName = "Chan", Age = 40, Nationality = "American" },
                new Author { AuthorId = 4, FirstName = "Kevin", LastName = "Wilson", Age = 46, Nationality = "American" },
                new Author { AuthorId = 5, FirstName = "Jenette", LastName = "McCurdy", Age = 32, Nationality = "American" },
                new Author { AuthorId = 6, FirstName = "Junji", LastName = "Ito", Age = 61, Nationality = "Japanese" },
                new Author { AuthorId = 7, FirstName = "Stephenie", LastName = "Meyer", Age = 51, Nationality = "American" },
                new Author { AuthorId = 8, FirstName = "Anne", LastName = "Rice", Age = 80, Nationality = "American" },
                new Author { AuthorId = 9, FirstName = "Charlotte Perkins", LastName = "Gilman", Age = 81, Nationality = "American" },
                new Author { AuthorId = 10, FirstName = "Bret", LastName = "Easton Ellis", Age = 60, Nationality = "American" },
                new Author { AuthorId = 11, FirstName = "Jessica", LastName = "Knoll", Age = 40, Nationality = "American" },
                new Author { AuthorId = 12, FirstName = "Sally", LastName = "Rooney", Age = 33, Nationality = "Irish" },
                new Author { AuthorId = 13, FirstName = "Jacqueline", LastName = "Harpman", Age = 79, Nationality = "Belgian" },
                new Author { AuthorId = 14, FirstName = "Franz", LastName = "Kafka", Age = 40, Nationality = "Austro-Hungarian" },
                new Author { AuthorId = 15, FirstName = "Otessa", LastName = "Moshfegh", Age = 43, Nationality = "American" },
                new Author { AuthorId = 16, FirstName = "Agustina", LastName = "Bazterrica", Age = 45, Nationality = "Argentinian" },
                new Author { AuthorId = 17, FirstName = "Toshikazu", LastName = "Kawaguchi", Age = 53, Nationality = "Japanese" }
            );

            // Titles
            modelBuilder.Entity<Title>().HasData(
                new Title
                {
                    TitleId = 1,
                    BookName = "I Hope This Finds You Well",
                    AuthorId = 1,
                    PageCount = 352,
                    ISBN = "9780063320376",
                    ReadingStatus = ReadingStatus.Read,
                    Rating = 5,
                    PublicationDate = new DateTime(2024, 5, 28),
                    CompletionDate = new DateTime(2024, 7, 2),
                    Review = "Smart, messy, and addicting—perfect if you love unhinged office drama and oversharing."
                },
                new Title
                {
                    TitleId = 2,
                    BookName = "Hidden Pictures",
                    AuthorId = 2,
                    PageCount = 300,
                    ISBN = "9781250819352",
                    ReadingStatus = ReadingStatus.ToBeRead,
                    PublicationDate = new DateTime(2022, 5, 10),
                    CompletionDate = null,
                    Review = null
                },
                new Title
                {
                    TitleId = 3,
                    BookName = "The School for Good Mothers",
                    AuthorId = 3,
                    PageCount = 336,
                    ISBN = "9781982156138",
                    ReadingStatus = ReadingStatus.CurrentlyReading,
                    PublicationDate = new DateTime(2022, 1, 4),
                    CompletionDate = null,
                    Review = null
                },
                new Title
                {
                    TitleId = 4,
                    BookName = "Nothing to See Here",
                    AuthorId = 4,
                    PageCount = 288,
                    ISBN = "9780062913487",
                    ReadingStatus = ReadingStatus.Read,
                    Rating = 4,
                    PublicationDate = new DateTime(2019, 10, 29),
                    CompletionDate = new DateTime(2020, 1, 15),
                    Review = "Tender, weird, and hilarious—with fire children somehow being the least chaotic part."
                },
                new Title
                {
                    TitleId = 5,
                    BookName = "I'm Glad My Mom Died",
                    AuthorId = 5,
                    PageCount = 320,
                    ISBN = "9781982185824",
                    ReadingStatus = ReadingStatus.Read,
                    Rating = 5,
                    PublicationDate = new DateTime(2022, 8, 9),
                    CompletionDate = new DateTime(2022, 8, 15),
                    Review = "A heartbreaking yet inspiring memoir about the complexities of mother-daughter relationships."
                },
                new Title
                {
                    TitleId = 6,
                    BookName = "Dissolving Classroom",
                    AuthorId = 6,
                    PageCount = 178,
                    ISBN = "9781942993858",
                    ReadingStatus = ReadingStatus.Read,
                    Rating = 4,
                    PublicationDate = new DateTime(2016, 10, 18),
                    CompletionDate = new DateTime(2024, 8, 18),
                    Review = "Peak Junji Ito chaos—apocalyptic guilt, melting people, and zero emotional stability."
                },
                new Title
                {
                    TitleId = 7,
                    BookName = "Tomie",
                    AuthorId = 6,
                    PageCount = 752,
                    ISBN = "9781421590561",
                    ReadingStatus = ReadingStatus.Read,
                    Rating = 5,
                    PublicationDate = new DateTime(2016, 12, 20),
                    CompletionDate = new DateTime(2024, 9, 1),
                    Review = "Eternal evil girlfriend who refuses to stay dead—10/10 toxic icon."
                },
                new Title
                {
                    TitleId = 8,
                    BookName = "Tombs: Junji Ito Story Collection",
                    AuthorId = 6,
                    PageCount = 344,
                    ISBN = "9781974736041",
                    ReadingStatus = ReadingStatus.ToBeRead,
                    Rating = null,
                    PublicationDate = new DateTime(2023, 3, 28),
                    CompletionDate = null,
                    Review = null
                },
                new Title
                {
                    TitleId = 9,
                    BookName = "The Liminal Zone",
                    AuthorId = 6,
                    PageCount = 207,
                    ISBN = "9781974726448",
                    ReadingStatus = ReadingStatus.ToBeRead,
                    Rating = null,
                    PublicationDate = new DateTime(2022, 7, 26),
                    CompletionDate = null,
                    Review = null
                },
                new Title
                {
                    TitleId = 10,
                    BookName = "Uzumaki",
                    AuthorId = 6,
                    PageCount = 648,
                    ISBN = "9781421561325",
                    ReadingStatus = ReadingStatus.Read,
                    Rating = 5,
                    PublicationDate = new DateTime(2013, 10, 15),
                    CompletionDate = new DateTime(2024, 9, 10),
                    Review = "Spiral-based cosmic horror that just keeps escalating into stranger and stranger nightmares."
                },
                new Title
                {
                    TitleId = 11,
                    BookName = "Twilight",
                    AuthorId = 7,
                    PageCount = 544,
                    ISBN = "9780316160179",
                    ReadingStatus = ReadingStatus.Read,
                    Rating = 4,
                    PublicationDate = new DateTime(2005, 10, 5),
                    CompletionDate = new DateTime(2024, 6, 20),
                    Review = "A guilty pleasure vampire romance that defined a generation."
                },
                new Title
                {
                    TitleId = 12,
                    BookName = "New Moon",
                    AuthorId = 7,
                    PageCount = 464,
                    ISBN = "9780316160193",
                    ReadingStatus = ReadingStatus.Read,
                    Rating = 4,
                    PublicationDate = new DateTime(2006, 9, 6),
                    CompletionDate = new DateTime(2024, 1, 20),
                    Review = "Sad girl semester + werewolves. Painful in a very specific teenage way."
                },
                new Title
                {
                    TitleId = 13,
                    BookName = "Eclipse",
                    AuthorId = 7,
                    PageCount = 528,
                    ISBN = "9780316160209",
                    ReadingStatus = ReadingStatus.Read,
                    Rating = 4,
                    PublicationDate = new DateTime(2007, 8, 7),
                    CompletionDate = new DateTime(2024, 2, 1),
                    Review = "Love triangle chaos, vampire politics, and a surprisingly fun big battle."
                },
                new Title
                {
                    TitleId = 14,
                    BookName = "Breaking Dawn",
                    AuthorId = 7,
                    PageCount = 768,
                    ISBN = "9780316067928",
                    ReadingStatus = ReadingStatus.Read,
                    Rating = 4,
                    PublicationDate = new DateTime(2008, 8, 2),
                    CompletionDate = new DateTime(2024, 2, 15),
                    Review = "Unhinged plot decisions back-to-back. You can’t defend it but you also can’t look away."
                },
                new Title
                {
                    TitleId = 15,
                    BookName = "Midnight Sun",
                    AuthorId = 7,
                    PageCount = 672,
                    ISBN = "9780316707046",
                    ReadingStatus = ReadingStatus.ToBeRead,
                    Rating = null,
                    PublicationDate = new DateTime(2020, 8, 4),
                    CompletionDate = null,
                    Review = null
                },
                new Title
                {
                    TitleId = 16,
                    BookName = "Interview with the Vampire",
                    AuthorId = 8,
                    PageCount = 368,
                    ISBN = "9780345337665",
                    ReadingStatus = ReadingStatus.Read,
                    Rating = 5,
                    PublicationDate = new DateTime(1976, 4, 12),
                    CompletionDate = new DateTime(2024, 9, 20),
                    Review = "Gothic, dramatic, and full of petty immortal men—exactly the vampire vibes you want."
                },
                new Title
                {
                    TitleId = 17,
                    BookName = "The Yellow Wall-Paper",
                    AuthorId = 9,
                    PageCount = 38,
                    ISBN = "9798880923137",
                    ReadingStatus = ReadingStatus.Read,
                    Rating = 5,
                    PublicationDate = new DateTime(1892, 1, 1),
                    CompletionDate = new DateTime(2024, 9, 25),
                    Review = "Short and claustrophobic—instant descent-into-madness classic."
                },
                new Title
                {
                    TitleId = 18,
                    BookName = "American Psycho",
                    AuthorId = 10,
                    PageCount = 399,
                    ISBN = "9780679735779",
                    ReadingStatus = ReadingStatus.ToBeRead,
                    Rating = null,
                    PublicationDate = new DateTime(1991, 3, 6),
                    CompletionDate = null,
                    Review = null
                },
                new Title
                {
                    TitleId = 19,
                    BookName = "Bright Young Women",
                    AuthorId = 11,
                    PageCount = 400,
                    ISBN = "9781501153235",
                    ReadingStatus = ReadingStatus.CurrentlyReading,
                    Rating = null,
                    PublicationDate = new DateTime(2023, 9, 19),
                    CompletionDate = null,
                    Review = "Victim-focused true-crime-adjacent thriller that actually centers the women."
                },
                new Title
                {
                    TitleId = 20,
                    BookName = "Normal People",
                    AuthorId = 12,
                    PageCount = 304,
                    ISBN = "9781984822185",
                    ReadingStatus = ReadingStatus.Read,
                    Rating = 4,
                    PublicationDate = new DateTime(2020, 2, 18),
                    CompletionDate = new DateTime(2024, 10, 1),
                    Review = "Emotionally damaging in a quiet way. Two people who need therapy instead of each other."
                },
                new Title
                {
                    TitleId = 21,
                    BookName = "I Who Have Never Known Men",
                    AuthorId = 13,
                    PageCount = 173,
                    ISBN = "9781945492600",
                    ReadingStatus = ReadingStatus.Read,
                    Rating = 5,
                    PublicationDate = new DateTime(1995, 1, 1),
                    CompletionDate = new DateTime(2024, 10, 10),
                    Review = "Bleak, eerie, and haunting—like being dropped into a nightmare you slowly get used to."
                },
                new Title
                {
                    TitleId = 22,
                    BookName = "The Metamorphosis",
                    AuthorId = 14,
                    PageCount = 96,
                    ISBN = "9781557427663",
                    ReadingStatus = ReadingStatus.Read,
                    Rating = 4,
                    PublicationDate = new DateTime(1915, 1, 1),
                    CompletionDate = new DateTime(2024, 10, 15),
                    Review = "Sad bug man classic. Short, weird, and surprisingly relatable in a capitalist hellscape."
                },
                new Title
                {
                    TitleId = 23,
                    BookName = "Lapvona",
                    AuthorId = 15,
                    PageCount = 320,
                    ISBN = "9780593300268",
                    ReadingStatus = ReadingStatus.ToBeRead,
                    Rating = null,
                    PublicationDate = new DateTime(2022, 6, 21),
                    CompletionDate = null,
                    Review = null
                },
                new Title
                {
                    TitleId = 24,
                    BookName = "Tender Is the Flesh",
                    AuthorId = 16,
                    PageCount = 224,
                    ISBN = "9781782275572",
                    ReadingStatus = ReadingStatus.Read,
                    Rating = 5,
                    PublicationDate = new DateTime(2017, 1, 1),
                    CompletionDate = new DateTime(2024, 10, 25),
                    Review = "So disturbing you have to pause, then keep reading anyway. Cannibalism as capitalism metaphor."
                },
                new Title
                {
                    TitleId = 25,
                    BookName = "Before the Coffee Gets Cold",
                    AuthorId = 17,
                    PageCount = 272,
                    ISBN = "9781335430991",
                    ReadingStatus = ReadingStatus.Read,
                    Rating = 5,
                    PublicationDate = new DateTime(2015, 12, 1),
                    CompletionDate = new DateTime(2024, 11, 1),
                    Review = "Soft time-travel feelings in a tiny café. Cozy but also quietly devastating."
                }
            );
        }
    }
}