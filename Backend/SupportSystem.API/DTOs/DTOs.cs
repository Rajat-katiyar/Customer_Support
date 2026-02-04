namespace SupportSystem.API.DTOs
{
    public record LoginRequest(string Username, string Password);
    public record LoginResponse(string Token, string Username, string Role);
    
    public record TicketCreateRequest(string Subject, string Description, string Priority);
    public record TicketResponse(int Id, string Subject, string Description, string Priority, string Status, DateTime CreatedAt, string CreatedBy, string? AssignedTo);
    
    public record CommentRequest(string Content, bool IsInternal = false);
    public record CommentResponse(int Id, string Content, string Author, bool IsInternal, DateTime CreatedAt);
    
    public record TicketUpdateRequest(string Status, int? AssignedToId);
}
