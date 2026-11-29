using CactusLang.Model.CodeStructure.Entities.Structs;
using CactusLang.Model.Symbols;

namespace CactusLang.Model.Types.EntityTypes.Objects;

public class InstanceObjectType : EntityType, IObject  {
    public InstanceObjectType(CactusStruct inner) : base(inner) {
        Instance = inner;
    }

    public CactusStruct Instance { get; }
    
    public override int Size { get; }

    public override string Name => $"object[{Instance.Name}]";
    public bool CanObject(object anotherObject) {
        throw new NotImplementedException();
    }

    public bool HasMethod(MethodSignature methodSignature) {
        throw new NotImplementedException();
    }

    public bool HasField(FieldSignature fieldSignature) {
        throw new NotImplementedException();
    }
}