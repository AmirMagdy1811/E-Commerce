using Microsoft.AspNetCore.Authorization;

namespace E_Commerce.Authentication.Filters;

public class HasPermissionAttribute(string permission) : AuthorizeAttribute(permission)
{
}