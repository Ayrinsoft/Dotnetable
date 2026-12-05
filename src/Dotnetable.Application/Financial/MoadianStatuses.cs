namespace Dotnetable.Application.Financial;

public static class MoadianStatuses
{
    public const byte NotSent = 0;
    public const byte Exported = 1;
    public const byte Submitted = 2;
    public const byte Accepted = 3;
    public const byte Rejected = 4;

    public static string Name(byte status) => status switch
    {
        Exported => "Exported",
        Submitted => "Submitted",
        Accepted => "Accepted",
        Rejected => "Rejected",
        _ => "Not sent",
    };
}
