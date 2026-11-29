using CactusLang.Model.Symbols;

namespace CactusLang.Model.Types.EntityTypes.Objects;

public interface IObject {
    public bool CanObject(Object anotherObject);

    public bool HasMethod(MethodSignature methodSignature);
    public bool HasField(FieldSignature fieldSignature);
}