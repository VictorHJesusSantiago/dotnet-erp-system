namespace ERP.Domain.Constants;

public static class UserManagementConstants
{
    public const int MaxUserNameLength = 100;
    public const int MaxEmailLength = 255;
    public const int MaxPhoneNumberLength = 20;
    public const int MaxRoleNameLength = 50;
    public const int MaxRoleDescriptionLength = 200;
    public const int MaxPermissionNameLength = 100;
    public const int MaxPermissionDescriptionLength = 200;
    public const int MaxGroupNameLength = 100;
    public const int MaxGroupDescriptionLength = 200;
    public const int MaxSessionTokenLength = 500;
    public const int MaxIpAddressLength = 45;
    public const int MaxUserAgentLength = 500;
    public const int MaxPasswordLength = 128;
    public const int MinPasswordLength = 8;
    public const int MaxFailedLoginAttempts = 5;
    public const int LockoutDurationMinutes = 15;
    public const int SessionTimeoutMinutes = 30;
    public const int MaxActiveSessions = 5;
    public const int PasswordExpiryDays = 90;
    public const int MaxRolesPerUser = 10;
    public const int MaxPermissionsPerRole = 100;
}
