namespace Hmay.Common.Entity.Entities;

/// <summary>
/// 基础实体接口 - 所有实体公共字段
/// </summary>
public interface IEntity
{
    long Id { get; set; }
    DateTime CreatedAt { get; set; }
    DateTime? UpdatedAt { get; set; }
}

/// <summary>
/// 软删除接口
/// </summary>
public interface ISoftDelete
{
    bool IsDeleted { get; set; }
    DateTime? DeletedAt { get; set; }
}

/// <summary>
/// 审计接口
/// </summary>
public interface IAuditable
{
    long? CreatedBy { get; set; }
    long? UpdatedBy { get; set; }
}
