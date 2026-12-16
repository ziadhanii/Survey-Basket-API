namespace API.Services;

public interface INotificationService
{
    Task SendNewPollsNotification(int? pollId = null);
}