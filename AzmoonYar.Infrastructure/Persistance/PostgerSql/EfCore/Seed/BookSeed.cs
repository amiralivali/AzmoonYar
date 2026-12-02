using AzmoonYar.Domain.Entities;
using AzmoonYar.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AzmoonYar.Infrastructure.Persistance.PostgerSql.EfCore.Seed;

public class BookSeed
{
    private static readonly DateTimeOffset CreatedAt =
        new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    private const long UserId = 1;

    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>().HasData(

            // ==========================================
            // First Grade
            // ==========================================

            new
            {
                Id = SystemBookIds.FirstGradeMath,
                BookName = "ریاضی اول ابتدایی",
                Grade = Grade.ElementaryFirst,
                BookSource = BookSource.System,
                Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Ffirst-grade-math.jpg",
                UserId,
                CreatedAt,
            },

            new
            {
                Id = SystemBookIds.FirstGradeScience,
                BookName = "علوم تجربی اول ابتدایی",
                Grade = Grade.ElementaryFirst,
                BookSource = BookSource.System,
                Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Ffirst-grade-science.jpg",
                UserId,
                CreatedAt
            },

            new
            {
                Id = SystemBookIds.FirstGradePersian,
                BookName = "فارسی اول ابتدایی",
                Grade = Grade.ElementaryFirst,
                BookSource = BookSource.System,
                Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Ffirst-grade-persian.jpg",
                UserId,
                CreatedAt
            },

            new
            {
                Id = SystemBookIds.FirstGradePersianWriting,
                BookName = "نگارش فارسی اول ابتدایی",
                Grade = Grade.ElementaryFirst,
                BookSource = BookSource.System,
                Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Ffirst-grade-persian-writing.jpg",
                UserId,
                CreatedAt
            },

            new
            {
                Id = SystemBookIds.FirstGradeQuran,
                BookName = "آموزش قرآن اول ابتدایی",
                Grade = Grade.ElementaryFirst,
                BookSource = BookSource.System,
                Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Ffirst-grade-quran.jpg",
                UserId,
                CreatedAt
            },

            // ==========================================
            // Second Grade
            // ==========================================

            new
            {
                Id = SystemBookIds.SecondGradeMath,
                BookName = "ریاضی دوم ابتدایی",
                Grade = Grade.ElementarySecond,
                BookSource = BookSource.System,
                Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Fsecond-grade-math.jpg",
                UserId,
                CreatedAt
            },

            new
            {
                Id = SystemBookIds.SecondGradeScience,
                BookName = "علوم تجربی دوم ابتدایی",
                Grade = Grade.ElementarySecond,
                BookSource = BookSource.System,
                Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Fsecond-grade-science.jpg",
                UserId,
                CreatedAt
            },

            new
            {
                Id = SystemBookIds.SecondGradePersian,
                BookName = "فارسی دوم ابتدایی",
                Grade = Grade.ElementarySecond,
                BookSource = BookSource.System,
                Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Fsecond-grade-persian.jpg",
                UserId,
                CreatedAt
            },

            new
            {
                Id = SystemBookIds.SecondGradePersianWriting,
                BookName = "نگارش فارسی دوم ابتدایی",
                Grade = Grade.ElementarySecond,
                BookSource = BookSource.System,
                Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Fsecond-grade-persian-writing.jpg",
                UserId,
                CreatedAt
            },

            new
            {
                Id = SystemBookIds.SecondGradeQuran,
                BookName = "آموزش قرآن دوم ابتدایی",
                Grade = Grade.ElementarySecond,
                BookSource = BookSource.System,
                Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Fsecond-grade-quran.jpg",
                UserId,
                CreatedAt
            },

            new
            {
                Id = SystemBookIds.SecondGradeHeavenlyGifts,
                BookName = "هدیه‌های آسمان دوم ابتدایی",
                Grade = Grade.ElementarySecond,
                BookSource = BookSource.System,
                Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Fsecond-grade-heavenly-gifts.jpg",
                UserId,
                CreatedAt
            },

            // ==========================================
            // Third Grade
            // ==========================================

            new
            {
                Id = SystemBookIds.ThirdGradeMath,
                BookName = "ریاضی سوم ابتدایی",
                Grade = Grade.ElementaryThird,
                BookSource = BookSource.System,
                Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Fthird-grade-math.jpg",
                UserId,
                CreatedAt
            },

            new
            {
                Id = SystemBookIds.ThirdGradeScience,
                BookName = "علوم تجربی سوم ابتدایی",
                Grade = Grade.ElementaryThird,
                BookSource = BookSource.System,
                Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Fthird-grade-science.jpg",
                UserId,
                CreatedAt
            },

            new
            {
                Id = SystemBookIds.ThirdGradePersian,
                BookName = "فارسی سوم ابتدایی",
                Grade = Grade.ElementaryThird,
                BookSource = BookSource.System,
                Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Fthird-grade-persian.jpg",
                UserId,
                CreatedAt
            },

            new
            {
                Id = SystemBookIds.ThirdGradePersianWriting,
                BookName = "نگارش فارسی سوم ابتدایی",
                Grade = Grade.ElementaryThird,
                BookSource = BookSource.System,
                Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Fthird-grade-persian-writing.jpg",
                UserId,
                CreatedAt
            },

            new
            {
                Id = SystemBookIds.ThirdGradeHeavenlyGifts,
                BookName = "هدیه‌های آسمان سوم ابتدایی",
                Grade = Grade.ElementaryThird,
                BookSource = BookSource.System,
                Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Fthird-grade-heavenly-gifts.jpg",
                UserId,
                CreatedAt
            },

            new
            {
                Id = SystemBookIds.ThirdGradeSocialStudies,
                BookName = "مطالعات اجتماعی سوم ابتدایی",
                Grade = Grade.ElementaryThird,
                BookSource = BookSource.System,
                Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Fthird-grade-social-studies.jpg",
                UserId,
                CreatedAt
            },
            
            new
             {
                 Id = SystemBookIds.ThirdGradeQuran,
                 BookName = "آموزش قرآن سوم ابتدایی",
                 Grade = Grade.ElementaryThird,
                 BookSource = BookSource.System,
                 Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Fthird-grade-quran.jpg",
                 UserId,
                 CreatedAt
             },
             
             // ==========================================
             // Fourth Grade
             // ==========================================
             
             new
             {
                 Id = SystemBookIds.FourthGradeQuran,
                 BookName = "آموزش قرآن چهارم ابتدایی",
                 Grade = Grade.ElementaryFourth,
                 BookSource = BookSource.System,
                 Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Ffourth-grade-quran.jpg",
                 UserId,
                 CreatedAt
             },
             
             new
             {
                 Id = SystemBookIds.FourthGradeHeavenlyGifts,
                 BookName = "هدیه‌های آسمان چهارم ابتدایی",
                 Grade = Grade.ElementaryFourth,
                 BookSource = BookSource.System,
                 Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Ffourth-grade-heavenly-gifts.jpg",
                 UserId,
                 CreatedAt
             },
             
             new
             {
                 Id = SystemBookIds.FourthGradePersian,
                 BookName = "فارسی چهارم ابتدایی",
                 Grade = Grade.ElementaryFourth,
                 BookSource = BookSource.System,
                 Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Ffourth-grade-persian.jpg",
                 UserId,
                 CreatedAt
             },
             
             new
             {
                 Id = SystemBookIds.FourthGradePersianWriting,
                 BookName = "نگارش فارسی چهارم ابتدایی",
                 Grade = Grade.ElementaryFourth,
                 BookSource = BookSource.System,
                 Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Ffourth-grade-persian-writing.jpg",
                 UserId,
                 CreatedAt
             },
             
             new
             {
                 Id = SystemBookIds.FourthGradeMath,
                 BookName = "ریاضی چهارم ابتدایی",
                 Grade = Grade.ElementaryFourth,
                 BookSource = BookSource.System,
                 Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Ffourth-grade-math.jpg",
                 UserId,
                 CreatedAt
             },
             
             new
             {
                 Id = SystemBookIds.FourthGradeScience,
                 BookName = "علوم تجربی چهارم ابتدایی",
                 Grade = Grade.ElementaryFourth,
                 BookSource = BookSource.System,
                 Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Ffourth-grade-science.jpg",
                 UserId,
                 CreatedAt
             },
             
             new
             {
                 Id = SystemBookIds.FourthGradeSocialStudies,
                 BookName = "مطالعات اجتماعی چهارم ابتدایی",
                 Grade = Grade.ElementaryFourth,
                 BookSource = BookSource.System,
                 Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Ffourth-grade-social-studies.jpg",
                 UserId,
                 CreatedAt
             },
             
             // ==========================================
             // Fifth Grade
             // ==========================================
             
             new
             {
                 Id = SystemBookIds.FifthGradeQuran,
                 BookName = "آموزش قرآن پنجم ابتدایی",
                 Grade = Grade.ElementaryFifth,
                 BookSource = BookSource.System,
                 Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Ffifth-grade-quran.jpg",
                 UserId,
                 CreatedAt
             },
             
             new
             {
                 Id = SystemBookIds.FifthGradeHeavenlyGifts,
                 BookName = "هدیه‌های آسمان پنجم ابتدایی",
                 Grade = Grade.ElementaryFifth,
                 BookSource = BookSource.System,
                 Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Ffifth-grade-heavenly-gifts.jpg",
                 UserId,
                 CreatedAt
             },
             
             new
             {
                 Id = SystemBookIds.FifthGradePersian,
                 BookName = "فارسی پنجم ابتدایی",
                 Grade = Grade.ElementaryFifth,
                 BookSource = BookSource.System,
                 Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Ffifth-grade-persian.jpg",
                 UserId,
                 CreatedAt
             },
             
             new
             {
                 Id = SystemBookIds.FifthGradePersianWriting,
                 BookName = "نگارش فارسی پنجم ابتدایی",
                 Grade = Grade.ElementaryFifth,
                 BookSource = BookSource.System,
                 Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Ffifth-grade-persian-writing.jpg",
                 UserId,
                 CreatedAt
             },
             
             new
             {
                 Id = SystemBookIds.FifthGradeMath,
                 BookName = "ریاضی پنجم ابتدایی",
                 Grade = Grade.ElementaryFifth,
                 BookSource = BookSource.System,
                 Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Ffifth-grade-math.jpg",
                 UserId,
                 CreatedAt
             },
             
             new
             {
                 Id = SystemBookIds.FifthGradeScience,
                 BookName = "علوم تجربی پنجم ابتدایی",
                 Grade = Grade.ElementaryFifth,
                 BookSource = BookSource.System,
                 Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Ffifth-grade-science.jpg",
                 UserId,
                 CreatedAt
             },
             
             new
             {
                 Id = SystemBookIds.FifthGradeSocialStudies,
                 BookName = "مطالعات اجتماعی پنجم ابتدایی",
                 Grade = Grade.ElementaryFifth,
                 BookSource = BookSource.System,
                 Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Ffifth-grade-social-studies.jpg",
                 UserId,
                 CreatedAt
             },
             
             // ==========================================
             // Sixth Grade
             // ==========================================
             
             new
             {
                 Id = SystemBookIds.SixthGradeQuran,
                 BookName = "آموزش قرآن ششم ابتدایی",
                 Grade = Grade.ElementarySixth,
                 BookSource = BookSource.System,
                 Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Fsixth-grade-quran.jpg",
                 UserId,
                 CreatedAt
             },
             
             new
             {
                 Id = SystemBookIds.SixthGradeHeavenlyGifts,
                 BookName = "هدیه‌های آسمان ششم ابتدایی",
                 Grade = Grade.ElementarySixth,
                 BookSource = BookSource.System,
                 Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Fsixth-grade-heavenly-gifts.jpg",
                 UserId,
                 CreatedAt
             },
             
             new
             {
                 Id = SystemBookIds.SixthGradePersian,
                 BookName = "فارسی ششم ابتدایی",
                 Grade = Grade.ElementarySixth,
                 BookSource = BookSource.System,
                 Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Fsixth-grade-persian.jpg",
                 UserId,
                 CreatedAt
             },
             
             new
             {
                 Id = SystemBookIds.SixthGradePersianWriting,
                 BookName = "نگارش فارسی ششم ابتدایی",
                 Grade = Grade.ElementarySixth,
                 BookSource = BookSource.System,
                 Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Fsixth-grade-persian-writing.jpg",
                 UserId,
                 CreatedAt
             },
             
             new
             {
                 Id = SystemBookIds.SixthGradeMath,
                 BookName = "ریاضی ششم ابتدایی",
                 Grade = Grade.ElementarySixth,
                 BookSource = BookSource.System,
                 Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Fsixth-grade-math.jpg",
                 UserId,
                 CreatedAt
             },
             
             new
             {
                 Id = SystemBookIds.SixthGradeScience,
                 BookName = "علوم تجربی ششم ابتدایی",
                 Grade = Grade.ElementarySixth,
                 BookSource = BookSource.System,
                 Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Fsixth-grade-science.jpg",
                 UserId,
                 CreatedAt
             },
             
             new
             {
                 Id = SystemBookIds.SixthGradeSocialStudies,
                 BookName = "مطالعات اجتماعی ششم ابتدایی",
                 Grade = Grade.ElementarySixth,
                 BookSource = BookSource.System,
                 Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Fsixth-grade-social-studies.jpg",
                 UserId,
                 CreatedAt
             },
             
             new
             {
                 Id = SystemBookIds.SixthGradeThinkingAndResearch,
                 BookName = "تفکر و پژوهش ششم ابتدایی",
                 Grade = Grade.ElementarySixth,
                 BookSource = BookSource.System,
                 Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Fsixth-grade-thinking-and-research.jpg",
                 UserId,
                 CreatedAt
             },
             
             new
             {
                 Id = SystemBookIds.SixthGradeWorkAndTechnology,
                 BookName = "کار و فناوری ششم ابتدایی",
                 Grade = Grade.ElementarySixth,
                 BookSource = BookSource.System,
                 Picture = "https://azmoonyar.s3.ir-thr-at1.arvanstorage.ir/System-picture%2Fsixth-grade-work-and-technology.jpg",
                 UserId,
                 CreatedAt
             }
            
            
        );
    }
}