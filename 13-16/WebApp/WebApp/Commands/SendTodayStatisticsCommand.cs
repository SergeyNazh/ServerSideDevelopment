using WebApp.Shared;

namespace WebApp.Commands
{
    public sealed record SendTodayStatisticsCommand() : ICommand<Result>;
}
