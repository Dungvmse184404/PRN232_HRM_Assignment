using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Results;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Features.Results.CreateRaceReport;

internal sealed class CreateRaceReportHandler(
    IResultRepository results,
    IRaceQueries races,
    IResultQueries resultQueries,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<CreateRaceReportCommand>
{
    public async Task<Result> Handle(CreateRaceReportCommand command, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } refereeId) 
            return Result.Failure(Error.Unauthorized("Chưa đăng nhập."));

        var race = await races.GetByIdAsync(command.RaceId, cancellationToken);
        if (race is null || race.Status != (short)RaceStatus.Finished)
            return Result.Failure(new Error("Race.NotFinished", "Cuộc đua chưa kết thúc."));

        var existingReport = await resultQueries.GetRaceReportAsync(command.RaceId, cancellationToken);
        if (existingReport is not null)
            return Result.Failure(new Error("Report.Exists", "Biên bản đã được lập cho cuộc đua này."));

        var report = RaceReport.Create(command.RaceId, refereeId, command.Summary);
        results.AddRaceReport(report);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Result.Success();
    }
}
