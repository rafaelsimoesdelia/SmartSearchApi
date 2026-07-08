namespace vivestone.bff.Application.Security
{
    public interface IIntegrationTokenProvider
    {
        Task<string> GetToken(string integrationName, IDictionary<string, string> data);        
    }
}
