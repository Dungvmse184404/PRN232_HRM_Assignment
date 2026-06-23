namespace HRM.Assignment.Racing.Domain.Enums;

// Enums of the Racing service. Stored as smallint (design §4).

public enum TournamentStatus : short
{
    Draft = 0,
    Published = 1,
    Ongoing = 2,
    Finished = 3,
    Cancelled = 4
}

public enum RaceStatus : short
{
    Scheduled = 0,
    RegistrationOpen = 1,
    RegistrationClosed = 2,
    Ongoing = 3,
    Finished = 4,
    Cancelled = 5
}

public enum RoundStatus : short
{
    Pending = 0,
    Ongoing = 1,
    Finished = 2
}

public enum JockeyStatus : short
{
    Active = 0,
    Inactive = 1
}

public enum EntryStatus : short
{
    Registered = 0,
    PendingApproval = 1,
    Approved = 2,
    Confirmed = 3,
    Rejected = 4,
    Withdrawn = 5
}

public enum InvitationStatus : short
{
    Pending = 0,
    Accepted = 1,
    Declined = 2,
    Confirmed = 3,
    Cancelled = 4
}

public enum AssignmentStatus : short
{
    Assigned = 0,
    Completed = 1,
    Cancelled = 2
}

public enum InspectionResult : short
{
    Eligible = 0,
    Ineligible = 1
}

public enum ViolationSeverity : short
{
    Minor = 0,
    Major = 1,
    Disqualify = 2
}

public enum ResultStatus : short
{
    Pending = 0,
    RefereeConfirmed = 1,
    Published = 2
}

public enum PrizeStatus : short
{
    Pending = 0,
    Paid = 1
}
