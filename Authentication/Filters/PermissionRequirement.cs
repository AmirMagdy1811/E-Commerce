using Microsoft.AspNetCore.Authorization;

namespace E_Commerce.Authentication.Filters;

public class PermissionRequirement(string permission) : IAuthorizationRequirement
{
    public string Permission { get; } = permission;
}