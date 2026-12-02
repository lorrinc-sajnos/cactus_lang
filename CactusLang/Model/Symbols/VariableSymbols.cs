using CactusLang.Model.CodeStructure;
using CactusLang.Model.CodeStructure.Entities;
using CactusLang.Model.Types;

namespace CactusLang.Model.Symbols;


public class VariableSymbol(CactusType type, string name) {
    public string Name { get; } = name;
    public CactusType Type { get; } = type;
}

public class FieldSymbol(IEntity parent, CactusType type, string name)
    : VariableSymbol(type, name)  {
    public IEntity Parent { get; } = parent;
}