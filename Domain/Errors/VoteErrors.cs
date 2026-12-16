namespace Domain.Errors;

public static class VoteErrors
{
    public static readonly Error DuplicatedVote = new(
        "Vote.DuplicatedVote",
        "This user has already voted before for this poll",
        409);


    public static readonly Error InvalidQuestions = new(
        "Vote.InvalidQuestion",
        "Invalid questions provided",
        400
    );
}