using System.Text;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace ScheduleBot.Commands;

public class BellCommand : ICommand
{
    private readonly ScheduleRepository _repository;

    public BellCommand(ScheduleRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(Update update, ITelegramBotClient botClient, CancellationToken ct)
    {
        var message = update.Message;
        if (message == null) return;

        var chatId = message.Chat.Id;
        var text = message.Text?.Trim() ?? "";
        var parts = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        var sb = new StringBuilder();

        if (parts.Length == 1)
        {
            sb.AppendLine("Использование: /break [группа]");
            sb.AppendLine("Например: /break 9");
        }
        else
        {
            string group = parts[1].ToUpper();

            var bells = _repository.GetBellSchedule(group);

            if (bells == null || !bells.Any())
            {
                await botClient.SendTextMessageAsync(
                    chatId: chatId,
                    text: $"Нет расписания звонков для группы {group}",
                    cancellationToken: ct
                );
                return;
            }

            foreach (var bell in bells.OrderBy(b => b.LessonNumber))
            {
                sb.AppendLine($"{bell.LessonNumber} урок: {bell.StartTime} - {bell.EndTime}");
                if (!string.IsNullOrEmpty(bell.BreakTime) && bell.BreakTime != "Конец занятий")
                {
                    sb.AppendLine($"Перемена: {bell.BreakTime}");
                }
            }

            try
            {
                var now = DateTime.Now.TimeOfDay;
                var currentLesson = bells
                    .FirstOrDefault(b =>
                        TimeSpan.Parse(b.StartTime) <= now &&
                        TimeSpan.Parse(b.EndTime) >= now);

                if (currentLesson != null)
                {
                    var timeLeft = TimeSpan.Parse(currentLesson.EndTime) - now;
                    sb.AppendLine($"\nСейчас {currentLesson.LessonNumber} урок");
                    sb.AppendLine($"До конца осталось: {timeLeft.Minutes} мин");
                }
                else
                {
                    var nextLesson = bells
                        .FirstOrDefault(b => TimeSpan.Parse(b.StartTime) > now);

                    if (nextLesson != null)
                    {
                        var timeToStart = TimeSpan.Parse(nextLesson.StartTime) - now;
                        sb.AppendLine($"\nСледующий урок ({nextLesson.LessonNumber}) через {timeToStart.Minutes} мин");
                    }
                    else
                    {
                        sb.AppendLine("\nУроки закончились!");
                    }
                }
            }
            catch
            {

            }
        }
        await botClient.SendTextMessageAsync(chatId, sb.ToString(), cancellationToken: ct);
    }
}