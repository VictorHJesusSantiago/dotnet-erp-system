namespace ERP.Application.DTOs.Common;

public class BaseDto
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? LastModifiedAt { get; set; }
    public string? LastModifiedBy { get; set; }
}

public class BaseDto<TId> where TId : notnull
{
    public TId Id { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? LastModifiedAt { get; set; }
    public string? LastModifiedBy { get; set; }
}

public class CreateDto
{
    public string? CreatedBy { get; set; }
}

public class UpdateDto
{
    public string? LastModifiedBy { get; set; }
}

public class DeleteDto
{
    public string? DeletedBy { get; set; }
    public string? Reason { get; set; }
}

public class LookupDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}

public class LookupDto<TId> where TId : notnull
{
    public TId Id { get; set; } = default!;
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}
