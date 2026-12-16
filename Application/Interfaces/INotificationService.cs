namespace Application.Services;

public interface INotificationService
{
    Task SendNewPollsNotification(int? pollId = null);
}