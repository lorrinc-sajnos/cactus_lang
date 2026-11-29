using CactusLang.Model.CodeStructure;

using CactusLang.Model.CodeStructure.Entities;
using CactusLang.Model.CodeStructure.Entities.Structs;
using CactusLang.Model.Symbols;
using CactusLang.Model.Types;

namespace CactusLang.Model.Scopes;

public class MethodScope : Scope {
    private readonly IEntity _mHolder;
    private VariableSymbol _thisPtr;

    public MethodScope(CactusStruct mHolder) {
        _mHolder = mHolder;
        _thisPtr = new VariableSymbol(_mHolder.MemberType.GetPointer(), "this");

        InitVariables();
    }

    private void InitVariables() {
        foreach (var varSymbol in _mHolder.GetFields()) {
            var result = AddVariable(new FieldSymbol(_mHolder, varSymbol.Symbol));
        }
    }

    public override CactusFunction? GetMatchingFunction(FuncCandidate signature) {
        if (_mHolder.ContainsMatchingMethod(signature))
            return _mHolder.GetMatchingMethod(signature);

        return base.GetMatchingFunction(signature);
    }
}