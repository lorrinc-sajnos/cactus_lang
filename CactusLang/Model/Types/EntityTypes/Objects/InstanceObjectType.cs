using CactusLang.Model.CodeStructure.Entities.Structs;
using CactusLang.Model.Symbols;

namespace CactusLang.Model.Types.EntityTypes.Objects;

public class InstanceObjectType : EntityType, IObject  {
    public InstanceObjectType(CactusStruct inner) : base(inner) {
        Instance = inner;
    }

    public CactusStruct Instance { get; }
    
    public override int Size { get; }
    public override bool CanImplicitCast(CactusType target) {
        throw new NotImplementedException();
    }

    public override string Name => $"object[{Instance.Name}]";
    public bool CanObject(object anotherObject) {
        throw new NotImplementedException();
    }

    public bool HasMethod(MethodSymbol methodSignature) {
        throw new NotImplementedException();
    }

    public bool HasField(FieldSymbol fieldSignature) {
        throw new NotImplementedException();
    }
}