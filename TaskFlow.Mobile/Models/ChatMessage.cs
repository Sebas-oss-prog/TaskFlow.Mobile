using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace TaskFlow.Mobile.Models;

[Table("chat_messages")]
public class ChatMessage : BaseModel
{
    [PrimaryKey("id", false)]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Column("sender_id")]
    public Guid SenderId { get; set; }

    [Column("receiver_id")]
    public Guid ReceiverId { get; set; }

    [Column("text")]
    public string Text { get; set; } = string.Empty;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Column("is_read")]
    public bool IsRead { get; set; }
}

// Расширение для ChatMessage с дополнительными свойствами для UI
public class ChatMessageViewModel : ChatMessage
{
    public string SenderName { get; set; } = string.Empty;

    // Вычисляемое свойство с проверкой на null
    public bool IsOwn
    {
        get
        {
            var currentUser = CurrentUser.User;
            return currentUser != null && SenderId == currentUser.Id;
        }
    }
}