using Microsoft.AspNetCore.Identity;

namespace IsAuds.Domain.Models;

public class EventsAppUser : IdentityUser
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
}