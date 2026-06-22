namespace InterviewQuiz.Api.Exceptions;

public class NotFoundException : Exception
{
    public string EntityName { get; }
    public Guid EntityId { get; }

    public NotFoundException(string entityName, Guid entityId)
        : base($"{entityName} com ID '{entityId}' não foi encontrado.")
    {
        EntityName = entityName;
        EntityId = entityId;
    }
}
