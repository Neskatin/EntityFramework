namespace SecureHive.EntityFramework.Abstractions;

public interface ITenantEntity
{
    Guid TenantId { get; set; }
}

public interface IUnitEntity : ITenantEntity
{
    Guid UnitId { get; set; }
}

public interface IDepartmentEntity : IUnitEntity
{
    Guid DepartmentId { get; set; }
}

public interface ITenantProvider
{
    Guid TenantId { get; }
}

public interface IUnitProvider
{
    Guid UnitId { get; }
}

public interface IDepartmentProvider
{
    Guid DepartmentId { get; }
}

public interface ISessionProvider : ITenantProvider, IUnitProvider, IDepartmentProvider
{
    void SetSession(Guid tenantId, Guid? unitId = null, Guid? departmentId = null);
}
