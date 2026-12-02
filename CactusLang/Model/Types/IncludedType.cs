using CactusLang.Model.CodeStructure.Entities.IncludedFiles;

namespace CactusLang.Model.Types;

/// <summary>
/// The type, that is included via a file
/// </summary>
/// <param name="origin"></param>
/// <param name="type"></param>
public class IncludedType(IncludedFile origin, CactusType type) : CactusType {
    public IncludedFile Origin { get; } = origin;
    public CactusType InnerType { get; } = type;

    public override string Name => Origin.Name + "." + InnerType.Name;
    public override int Size { get; } = type.Size;
    public override bool CanImplicitCast(CactusType target) => InnerType.CanImplicitCast(target);
}