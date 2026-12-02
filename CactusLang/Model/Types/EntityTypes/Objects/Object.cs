using CactusLang.Model.Symbols;

namespace CactusLang.Model.Types.EntityTypes.Objects;

public interface IObject {
    public bool CanObject(Object anotherObject);

    public bool HasMethod(MethodSymbol methodSignature);
    public bool HasField(FieldSymbol fieldSignature);
}