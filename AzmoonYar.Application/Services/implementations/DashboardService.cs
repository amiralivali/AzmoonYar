using AzmoonYar.Application.Caching;
using AzmoonYar.Application.DTOs.ActivityLog;
using AzmoonYar.Application.DTOs.Dashboard;
using AzmoonYar.Application.Repositories;
using AzmoonYar.Application.Services.Interfaces;
using AzmoonYar.Domain.Entities;
using AzmoonYar.Domain.Enums;

namespace AzmoonYar.Application.Services.implementations;

public class DashboardService(IBookRepository bookRepository,
    IQuestionRepository questionRepository,
    IExamRepository  examRepository,
    IActivityLogRepository activityLogRepository,
    DashboardCache dashboardCache) : IDashboardService
{
    public Task<SummaryDto> GetSummaryAsync(long userId,
        CancellationToken cancellationToken = default)
    {
        return dashboardCache.GetSummaryAsync(
            userId,
            ct => GetSummaryFromDatabaseAsync(userId, ct),
            cancellationToken);
    }

    private async Task<SummaryDto> GetSummaryFromDatabaseAsync(long userId,
        CancellationToken cancellationToken)
    {
        var totalBooks =
            await bookRepository.CountAsync(userId,cancellationToken);

        var totalLessons =
            await bookRepository.GetLessonCount(userId,cancellationToken);

        var totalQuestions =
            await questionRepository.CountAsync(userId,cancellationToken);

        var totalExams =
            await examRepository.CountAsync(userId,cancellationToken);

        var typeCounts =
            await questionRepository.CountByTypeAsync(userId,cancellationToken);

        var recentLogs =
            await activityLogRepository.GetRecent(userId,cancellationToken);

        return new SummaryDto(
            totalBooks,
            totalLessons,
            totalQuestions,
            totalExams,
            typeCounts.Select(ToDto).ToList(),
            recentLogs.Select(ToDto).ToList()
        );
    }

    private static ActivityLogDto ToDto(ActivityLog log)
        => new(log.Id, log.Message, log.CreatedAt);

    private static QuestionTypeCountDto ToDto(
        KeyValuePair<QuestionType, int> item)
        => new(item.Key, item.Value);
}