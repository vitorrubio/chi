namespace Vlr.Assistant.Domain.Approvals;

public enum ApprovalAction
{
    OverwriteFile = 1,
    DeleteFile = 2,
    ApplyPatch = 3,
    GitPush = 4,
    ChangeHome = 5,
    ChangeProjectRoots = 6
}
