using TaskFlow.Mobile.Models;

namespace TaskFlow.Mobile.Services;

public interface IOllamaService
{
    Task<string> GetResponseAsync(string userMessage, User? currentUser);
}
