using CactusLang.Model.Symbols;
using CactusLang.Model.Types;

namespace CactusLang.Model.CodeStructure;

public abstract class CactusVariable(FieldSymbol symbol) {
    public string Name => symbol.Name;
    public FieldSymbol Symbol => symbol;
    public CactusType Type => symbol.Type;
    
    //public abstract string CName { get; }
}