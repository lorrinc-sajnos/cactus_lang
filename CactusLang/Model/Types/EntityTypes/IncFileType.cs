using CactusLang.Model.CodeStructure.Entities.IncludedFiles;

namespace CactusLang.Model.Types.EntityTypes;

public class IncFileType(IncludedFile file) : EntityType(file) {
    public IncludedFile File { get; } = file;
    public override string Name => File.Name;
    public override int Size => 0;

    public override bool IsAbstract => true;
    public override bool CanImplicitCast(CactusType target) => false;
}