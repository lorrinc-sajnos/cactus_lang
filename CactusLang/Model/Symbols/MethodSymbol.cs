using CactusLang.Model.CodeStructure.Entities;
using CactusLang.Model.Types;
using CactusLang.Tags;

namespace CactusLang.Model.Symbols;

public class MethodSymbol(CactusType retType, string name, CactusFile parent) {
    public FileSymbol FileSymbol { get; } = parent.Symbol;

    public IEntity Parent { get; } = parent;
    public string Name { get; } = name;
    public CactusType ReturnType { get; } = retType;
    public OrderedDictionary<string, VariableSymbol> Params { get; } = new();

    public void AddParameter(VariableSymbol parameter) {
        Params.Add(parameter.Name, parameter);
    }

    public List<VariableSymbol> GetParameters() => Params.Values.ToList();


    public bool ExactSignatureMatch(FuncCandidate cand) {
        if (!Name.Equals(cand.Name)) return false;
        if (Params.Count != cand.Params.Count) return false;

        for (int i = 0; i < Params.Values.Count; i++) {
            if (!Params.GetAt(i).Equals(cand.Params[i])) return false;
        }

        if (cand.ReturnType != null && ReturnType != cand.ReturnType) return false;

        return true;
    }

    public bool DoesMatchCandidate(FuncCandidate filter) {
        if (Name != filter.Name) return false;
        if (Params.Count != filter.Params.Count) return false;

        for (int i = 0; i < Params.Count; i++) {
            var currParam = Params.GetAt(i).Value;
            var filterType = filter.Params[i];

            if (currParam.Type.AcceptVarOfThisType(filterType))
                return true;
                
                
            return false;
        }

        return true;
    }

    public override bool Equals(object? obj) {
        if (!(obj is MethodSymbol other)) return false;
        return Equals(other);
    }

    private bool Equals(MethodSymbol other) {
        if (!FileSymbol.Equals(other.FileSymbol))
            return false;
        if (!Name.Equals(other.Name))
            return false;
        if (!ReturnType.Equals(other.ReturnType))
            return false;

        if (Params.Count != other.Params.Count)
            return false;
        for (int i = 0; i < Params.Count; i++) {
            var thisParam = Params.GetAt(i).Value;
            var otherParam = other.Params.GetAt(i).Value;

            if (!thisParam.Equals(otherParam))
                return false;
        }

        return true;
    }

    public override int GetHashCode() {
        return HashCode.Combine(FileSymbol, Name, ReturnType, Params);
    }
}

public readonly struct FuncCandidate(string name, List<CactusType> parameters, CactusType? retType = null) {
    public string Name { get; } = name;
    public List<CactusType> Params { get; } = parameters;
    public CactusType? ReturnType { get; } = retType;
    private string _retType => ReturnType is not null ? ReturnType.Name : "??";

    public override string ToString() =>
        $"func_cand[{_retType} {Name}({string.Join(", ", Params.Select(p => p.GetType().Name))})]))";
}