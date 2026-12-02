using AzmoonYar.Domain.Enums;

namespace AzmoonYar.API.Contracts.Book;

public record CreateBookRequest(string BookName, Grade Grade,IFormFile? Picture,string? BookDescription,List<CreateLessonRequest> LessonRequests);