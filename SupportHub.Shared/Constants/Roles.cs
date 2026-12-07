namespace SupportHub.Shared.Constants;

public static class Roles
{
    public const string SuperAdmin = "SuperAdmin";
    public const string Admin = "Admin";
    public const string User = "User";
    public const string SupportAgent = "SupportAgent";

    public const string TicketUsers = Admin + "," + User + "," + SupportAgent;

    public static readonly string[] All = { SuperAdmin, Admin, User, SupportAgent };
}
