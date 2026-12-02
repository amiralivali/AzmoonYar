using AzmoonYar.Domain.Enums;

namespace AzmoonYar.Application.DTOs.Book;

public record BookDto(long Id,string BookName,Grade Grade,string? Picture,BookSource BookSource,string? BookDescription,DateTimeOffset CreatedAt,List<LessonDto> Lessons);