namespace Domain.Errors;

public static class RoleErrors
{
    public static readonly Error RoleNotFound =
        new("Role.NotFound", "Role not found", 404);

    public static readonly Error DuplicatedRole =
        new("Role.DuplicatedRole", "Another role with the same name is already exists", 409);

    public static readonly Error InvalidPermissions =
        new("Role.InvalidPermissions", "Invalid permissions", 400);
}