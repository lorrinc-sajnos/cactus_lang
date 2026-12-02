using CactusLang.Model.Types;

namespace CactusLang.Model.Objects;

public class ObjectType(CactusType instanceType) : CactusType {
    public override string Name => $"object[{InstanceType.Name}]";
    public override int Size => -1;
    public override bool CanImplicitCast(CactusType target) {
        throw new NotImplementedException();
    }

    public CactusType InstanceType { get; } = instanceType;

}