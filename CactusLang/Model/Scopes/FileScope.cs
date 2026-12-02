using CactusLang.Model.CodeStructure;
using CactusLang.Model.CodeStructure.Entities;
using CactusLang.Model.CodeStructure.Entities.Structs;
using CactusLang.Model.Symbols;
using CactusLang.Model.Types;
using CactusLang.Semantics;
using CactusLang.Semantics.Errors;

namespace CactusLang.Model.Scopes;

public class FileScope : Scope {
    private readonly CactusFile _cactusFile;
    public Scope CurrentScope { get; private set; }
    private  readonly ErrorHandler _errorHandler;
    public FileTypeTable FileTypeTable { get; }

    public FileScope(CactusFile cactusFile, ErrorHandler errorHandler) {
        _cactusFile = cactusFile;
        CurrentScope = this;
        FileTypeTable = new FileTypeTable(cactusFile);
    }

    public void StepIn() {
        Scope newScope = CurrentScope.CreateChild();
        CurrentScope = newScope;
    }

    public void StepInMethod(CactusStruct cactusStruct) {
        MethodScope newScope = new MethodScope(cactusStruct);
        CurrentScope.AddChild(newScope);
        CurrentScope = newScope;
    }

    public void StepOut() {
        CurrentScope = CurrentScope!.Parent;
    }

    //public override FunctionSymbol? GetExactFunction(FuncId id) => _fileFunctionStore.GetExactFunction(id);

    public override CactusMethod? GetMatchingFunction(FuncCandidate sign) => _cactusFile.Methods.GetMatchingFunction(sign);
    
    public override int GetScopeDepth() => 0;

    public override VariableSymbol? GetVariable(string id) {
        var result = base.GetVariable(id);
        if (result != null) return result;
        //If result is null, try to read from file
        return null;
    }
    
    
    public override CactusType? GetTypeFromCode(string rawCode) {
        return FileTypeTable.GetFromCode(rawCode);
    }

    public override CactusType GetType(GrammarParser.TypeContext type) => FileTypeTable.GetFromCtx(type);
}