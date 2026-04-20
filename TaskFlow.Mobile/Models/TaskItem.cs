using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace TaskFlow.Mobile.Models;

[Table("tasks")]
public class TaskItem : BaseModel
{
    [PrimaryKey("id", false)]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Column("title")]
    public string Title { get; set; } = string.Empty;

    [Column("description")]
    public string Description { get; set; } = string.Empty;

    [Column("responsible_id")]
    public Guid? ResponsibleId { get; set; }

    [Column("assigned_by_id")]
    public Guid? AssignedById { get; set; }

    [Column("due_date")]
    public DateTime? DueDate { get; set; }

    [Column("status")]
    public string Status { get; set; } = TaskStatuses.New;

    [Column("priority")]
    public string Priority { get; set; } = "Средний";

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}

// Расширение для TaskItem с дополнительными свойствами для UI
public class TaskItemViewModel : TaskItem
{
    public string ResponsibleName { get; set; } = "Не назначен";
    public string AssignedByName { get; set; } = "Система";
    public bool IsCompleted => string.Equals(Status, TaskStatuses.Completed, StringComparison.OrdinalIgnoreCase);

    // Свойство для определения, может ли пользователь редактировать задачу
    public bool CanEdit
    {
        get
        {
            var currentUser = CurrentUser.User;
            if (currentUser == null) return false;

            // Админ может редактировать все задачи
            if (CurrentUser.IsAdmin) return true;

            // Обычный пользователь может редактировать только свои задачи
            return ResponsibleId == currentUser.Id;
        }
    }
}