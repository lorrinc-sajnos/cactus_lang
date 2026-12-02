using CactusLang.Model.Symbols;
using CactusLang.Model.Types;
using CactusLang.Util;

namespace CactusLang.Model.CodeStructure.Entities;

public class CactusField(FieldSymbol symbol, IEntity parent): IHaveName {
    public IEntity Parent { get; } = parent;
    public string Name => symbol.Name;
    public FieldSymbol Symbol => symbol;
    public CactusType Type => symbol.Type;
    //override public string CName => Parent.MemberType.CName+"_"+Name;
}