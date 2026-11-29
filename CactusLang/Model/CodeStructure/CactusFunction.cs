using CactusLang.Model.CodeStructure.CodeBlocks;
using CactusLang.Model.Symbols;
using CactusLang.Model.Types;
using CactusLang.Tags;

namespace CactusLang.Model.CodeStructure;

public abstract class CactusFunction {
    protected readonly CodeBlock _codeBody;
    public CodeBlock CodeBody => _codeBody;
    public FunctionSymbol Symbol { get; protected init; }
    public TagContainer TagContainer { get; } = new();
    public CactusFile CactusFile { get; protected init; }
    public string Name => Symbol.Name;
    public CactusType ReturnType => Symbol.ReturnType;
    public FunctionSignature GetSignature => new(Symbol);

    protected CactusFunction(CactusFile cactusFile, FunctionSymbol symbol) {
        Symbol = symbol;
        _codeBody = new CodeBlock(this);
        CactusFile = cactusFile;
    }

    //public abstract string CName { get; }
}