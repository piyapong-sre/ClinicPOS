namespace Clinic.Application.Auth;

/// <summary>
/// Static class containing all permission constants.
/// </summary>
public static class Permissions
{
    // Patient permissions
    public const string PatientsView = "PatientsView";
    public const string PatientsCreate = "PatientsCreate";
    public const string PatientsEdit = "PatientsEdit";
    public const string PatientsDelete = "PatientsDelete";

    // Appointment permissions
    public const string AppointmentsView = "AppointmentsView";
    public const string AppointmentsCreate = "AppointmentsCreate";
    public const string AppointmentsEdit = "AppointmentsEdit";
    public const string AppointmentsDelete = "AppointmentsDelete";

    // User management permissions
    public const string UsersView = "UsersView";
    public const string UsersCreate = "UsersCreate";
    public const string UsersEdit = "UsersEdit";
    public const string UsersDelete = "UsersDelete";

    // Branch management permissions
    public const string BranchesView = "BranchesView";
    public const string BranchesCreate = "BranchesCreate";
    public const string BranchesEdit = "BranchesEdit";
    public const string BranchesDelete = "BranchesDelete";

    /// <summary>
    /// Get all permissions for a given role.
    /// </summary>
    public static IReadOnlyList<string> GetPermissionsForRole(string roleName)
    {
        return roleName switch
        {
            "Admin" => new[]
            {
                PatientsView, PatientsCreate, PatientsEdit, PatientsDelete,
                AppointmentsView, AppointmentsCreate, AppointmentsEdit, AppointmentsDelete,
                UsersView, UsersCreate, UsersEdit, UsersDelete,
                BranchesView, BranchesCreate, BranchesEdit, BranchesDelete
            },
            "User" => new[]
            {
                PatientsView, PatientsCreate, PatientsEdit,
                AppointmentsView, AppointmentsCreate, AppointmentsEdit,
                BranchesView
            },
            "Viewer" => new[]
            {
                PatientsView,
                AppointmentsView,
                BranchesView
            },
            _ => Array.Empty<string>()
        };
    }
}
