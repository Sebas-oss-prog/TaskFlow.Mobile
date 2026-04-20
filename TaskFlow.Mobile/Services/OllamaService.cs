using System.Text;
using System.Text.Json;
using TaskFlow.Mobile.Models;

namespace TaskFlow.Mobile.Services;

public class OllamaService : IOllamaService
{
    private const string OllamaUrl = "http://localhost:11434/api/chat";
    private readonly HttpClient _httpClient = new() { Timeout = TimeSpan.FromSeconds(60) };

    public async Task<string> GetResponseAsync(string userMessage, User? currentUser)
    {
        try
        {
            var systemPrompt = $"""
                Ты — полезный AI-помощник по управлению задачами в Слободском РайПО.
                Помогай формулировать задачи, улучшать поручения и подсказывать приоритет.
                Отвечай кратко, вежливо и по делу.
                Не создавай задачи сам и не выдавай себя за систему автоматизации.

                Текущий пользователь: {currentUser?.FullName} ({currentUser?.Role})
                """;

            var payload = new
            {
                model = "phi4-mini",
                messages = new object[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user", content = userMessage }
                },
                stream = false,
                temperature = 0.7
            };

            var response = await _httpClient.PostAsync(
                OllamaUrl,
                new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json"));

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            using var document = JsonDocument.Parse(json);

            return document.RootElement
                       .GetProperty("message")
                       .GetProperty("content")
                       .GetString()
                   ?? "Не удалось получить ответ от Ollama.";
        }
        catch (Exception ex)
        {
            return $"Ошибка подключения к Ollama: {ex.Message}";
        }
    }
}
