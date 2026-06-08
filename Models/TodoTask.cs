using System.ComponentModel.DataAnnotations;

namespace TodoApi.Models;

public class TodoTask
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    public bool IsCompleted { get; set; } = false;
    
    public DateTime DueDate { get; set; }
}
