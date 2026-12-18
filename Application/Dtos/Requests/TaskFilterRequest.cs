using Domain.Enums;

namespace Application.Dtos.Requests;
public class TaskFilterRequest
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }

    public string? Name { get; set; }
    public PriorityEnum? Priority { get; set; }
    public StatusEnum? Status { get; set; }
    public DateTime? LimitDate { get; set; }
    public string SortBy { get; set; } = "Priority";
    public bool Descending { get; set; }
}
