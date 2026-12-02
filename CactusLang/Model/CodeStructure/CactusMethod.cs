using CactusLang.Model.CodeStructure.CodeBlocks;
using CactusLang.Model.Symbols;
using CactusLang.Model.Types;
using CactusLang.Tags;

namespace CactusLang.Model.CodeStructure.Entities;

public class CactusMethod{
    public IEntity Parent { get; }
    protected readonly CodeBlock _codeBody;
    public CodeBlock CodeBody => _codeBody;
    public MethodSymbol Symbol { get; protected init; }
    public TagContainer TagContainer { get; } = new();
    public string Name => Symbol.Name;
    public CactusType ReturnType => Symbol.ReturnType;

    public CactusMethod(IEntity parent, MethodSymbol symbol) {
        Symbol = symbol;
        _codeBody = new CodeBlock(this);
        Parent = parent;
    }
}