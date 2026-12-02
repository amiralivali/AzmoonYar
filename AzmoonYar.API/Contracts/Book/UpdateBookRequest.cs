using AzmoonYar.Domain.Enums;

namespace AzmoonYar.API.Contracts.Book;

public record UpdateBookRequest(string BookName, Grade Grade,IFormFile? Picture,string? BookDescription,List<UpdateLessonRequest> UpdateLessonRequests);