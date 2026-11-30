using CactusLang.Model.CodeStructure;
using CactusLang.Model.CodeStructure.Entities;
using CactusLang.Model.Types;

namespace CactusLang.Model.Symbols;

public class FieldSymbol(IEntity parent, CactusType type, string name)  {
    public IEntity Parent { get; } = parent;
    public string Name { get; } = name;
    public CactusType Type { get; } = type;

    //public VariableSymbol(CactusType type, string name) : this(type, 0, name) { }

    public string CName => Name;
}