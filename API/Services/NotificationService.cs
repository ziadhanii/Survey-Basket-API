namespace API.Services;

public class NotificationService(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager,
    IHttpContextAccessor httpContextAccessor,
    IEmailSender emailSender,
    IConfiguration configuration) : INotificationService
{
    public async Task SendNewPollsNotification(int? pollId = null)
    {
        IEnumerable<Poll> polls = [];

        if (pollId.HasValue)
        {
            var poll = await context.Polls.SingleOrDefaultAsync(x => x.Id == pollId && x.IsPublished);

            polls = [poll!];
        }
        else
        {
            polls = await context.Polls
                .Where(x => x.IsPublished && x.StartsAt == DateOnly.FromDateTime(DateTime.UtcNow))
                .AsNoTracking()
                .ToListAsync();
        }

        var members = await userManager.GetUsersInRoleAsync(DefaultRoles.Member);

        var users = members.Where(x => x.EmailConfirmed && !x.IsDisabled).ToList();

        var configuredUrl = configuration["ClientAppUrl"];

        var clientUrl = string.IsNullOrWhiteSpace(configuredUrl)
            ? httpContextAccessor.HttpContext?.Request.Headers.Origin.ToString() ?? string.Empty
            : configuredUrl;

        foreach (var poll in polls)
        {
            foreach (var user in users)
            {
                var placeholders = new Dictionary<string, string>
                {
                    { "{{name}}", user.FirstName },
                    { "{{pollTill}}", poll.Title },
                    { "{{endDate}}", poll.EndsAt.ToString() },
                    { "{{url}}", $"{clientUrl}/available-polls/{poll.Id}/vote" }
                };

                var body = EmailBodyBuilder.GenerateEmailBody("PollNotification", placeholders);

                await emailSender.SendEmailAsync(user.Email!, $"📣 Survey Basket: New Poll - {poll.Title}", body);
            }
        }
    }
}