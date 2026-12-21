namespace VitalO.Interface.IService
{
    public sealed record RetrievedKnowledgeSnippet(int KnowledgeItemId, string Domain, string Title, string Content, double Score);

    public interface IKnowledgeRetrieverService
    {
        Task<IReadOnlyList<RetrievedKnowledgeSnippet>> RetrieveAsync(string query, string? domainHint, int topK = 5, CancellationToken ct = default);
    }
}