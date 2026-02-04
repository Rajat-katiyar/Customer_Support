using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SupportSystem.API.Data;
using SupportSystem.API.DTOs;
using SupportSystem.API.Models;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// Authentication
var key = Encoding.ASCII.GetBytes("SuperSecretKeyThatIsAtLeast32CharsLong!");
builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

// --- Auth Endpoints ---
app.MapPost("/api/login", async (LoginRequest request, AppDbContext db) =>
{
    var user = await db.Users.FirstOrDefaultAsync(u => u.Username == request.Username && u.Password == request.Password);
    if (user == null) return Results.Unauthorized();

    var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
    var tokenDescriptor = new SecurityTokenDescriptor
    {
        Subject = new ClaimsIdentity(new[] 
        { 
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
        }),
        Expires = DateTime.UtcNow.AddDays(7),
        SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
    };
    var token = tokenHandler.CreateToken(tokenDescriptor);
    
    return Results.Ok(new LoginResponse(tokenHandler.WriteToken(token), user.Username, user.Role));
});

// --- Ticket Endpoints ---
app.MapPost("/api/tickets", async (TicketCreateRequest request, AppDbContext db, ClaimsPrincipal user) =>
{
    var userId = int.Parse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
    var ticket = new Ticket
    {
        Subject = request.Subject,
        Description = request.Description,
        Priority = request.Priority,
        UserId = userId,
        CreatedAt = DateTime.UtcNow,
        Status = "Open"
    };

    db.Tickets.Add(ticket);
    await db.SaveChangesAsync();
    return Results.Created($"/api/tickets/{ticket.Id}", ticket);
}).RequireAuthorization();

app.MapGet("/api/tickets", async (AppDbContext db, ClaimsPrincipal user) =>
{
    var userId = int.Parse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
    var role = user.FindFirst(ClaimTypes.Role)?.Value;

    IQueryable<Ticket> query = db.Tickets.Include(t => t.User).Include(t => t.AssignedTo);
    
    if (role != "Admin")
    {
        query = query.Where(t => t.UserId == userId);
    }

    var tickets = await query.Select(t => new TicketResponse(
        t.Id, t.Subject, t.Description, t.Priority, t.Status, t.CreatedAt, t.User!.Username, t.AssignedTo != null ? t.AssignedTo.Username : null
    )).ToListAsync();

    return Results.Ok(tickets);
}).RequireAuthorization();

app.MapPatch("/api/tickets/{id}", async (int id, TicketUpdateRequest request, AppDbContext db) =>
{
    var ticket = await db.Tickets.FindAsync(id);
    if (ticket == null) return Results.NotFound();

    ticket.Status = request.Status;
    if (request.AssignedToId.HasValue)
    {
        ticket.AssignedToId = request.AssignedToId;
    }

    await db.SaveChangesAsync();
    return Results.NoContent();
}).RequireAuthorization("AdminOnly");

// --- Comments Endpoints ---
app.MapPost("/api/tickets/{id}/comments", async (int id, CommentRequest request, AppDbContext db, ClaimsPrincipal user) =>
{
    var userId = int.Parse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
    var role = user.FindFirst(ClaimTypes.Role)?.Value;
    
    var ticket = await db.Tickets.FindAsync(id);
    if (ticket == null) return Results.NotFound();

    if (role != "Admin" && ticket.UserId != userId) return Results.Forbid();
    if (request.IsInternal && role != "Admin") return Results.Forbid();

    var comment = new Comment
    {
        TicketId = id,
        UserId = userId,
        Content = request.Content,
        IsInternal = request.IsInternal,
        CreatedAt = DateTime.UtcNow
    };

    db.Comments.Add(comment);
    await db.SaveChangesAsync();
    return Results.Ok();
}).RequireAuthorization();

app.MapGet("/api/tickets/{id}/comments", async (int id, AppDbContext db, ClaimsPrincipal user) =>
{
    var userId = int.Parse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
    var role = user.FindFirst(ClaimTypes.Role)?.Value;

    var ticket = await db.Tickets.FindAsync(id);
    if (ticket == null) return Results.NotFound();

    if (role != "Admin" && ticket.UserId != userId) return Results.Forbid();

    var query = db.Comments.Include(c => c.User).Where(c => c.TicketId == id);
    if (role != "Admin")
    {
        query = query.Where(c => !c.IsInternal);
    }

    var comments = await query.Select(c => new CommentResponse(
        c.Id, c.Content, c.User!.Username, c.IsInternal, c.CreatedAt
    )).ToListAsync();

    return Results.Ok(comments);
}).RequireAuthorization();

app.Run();
