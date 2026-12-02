using System.Runtime.CompilerServices;
using System.Text;
using CactusLang.Compiling;
using CactusLang.Model.CodeStructure;
/*using CactusLang.Model.Types;

namespace CactusLang.Model.Symbols;

public record FunctionSignature(
    string Name,
    List<CactusType> Params,
    CactusType ReturnType)
    : IEquatable<FunctionSignature> {
    public FunctionSignature(string s, List<VariableSymbol> toList, CactusType returnType) :
        this(s, toList.Select(v => v.Type).ToList(), returnType) {
    }

    public FunctionSignature(FunctionSymbol symbol) :
        this(
            symbol.Name,
            symbol.GetParameters().Select(p => p.Type).ToList(),
            symbol.ReturnType) {
    }

    public void AddParam(CactusType param) {
        Params.Add(param);
    }

    public bool ExactMatch(FuncCandidate cand) {
        if (!Name.Equals(cand.Name)) return false;
        if (Params.Count != cand.Params.Count) return false;

        for (int i = 0; i < Params.Count; i++) {
            if (!Params[i].Equals(cand.Params[i])) return false;
        }

        if (cand.ReturnType != null && ReturnType != cand.ReturnType) return false;

        return true;
    }

    public bool DoesMatch(FuncCandidate cand) {
        if (!Name.Equals(cand.Name)) return false;
        if (Params.Count != cand.Params.Count) return false;

        for (int i = 0; i < Params.Count; i++) {
            if (!Params[i].CanBeUsedAs(cand.Params[i])) return false;
        }

        if (cand.ReturnType != null && ReturnType != cand.ReturnType) return false;

        return true;
    }

    public virtual bool Equals(FunctionSignature? other) {
        if (other is null) return false;
        
        if (Name != other.Name) return false;
        if (Params.Count != other.Params.Count) return false;

        for (int i = 0; i < Params.Count; i++)
            if (!Params[i].Equals(other.Params[i]))
                return false;

        if (ReturnType != other.ReturnType) return false;

        return true;
    }

    public override int GetHashCode() {
        return HashCode.Combine(Name, Params);
    }


    public override string ToString() {
        StringBuilder sb = new();
        sb.Append($"{Name}(");
        for (int i = 0; i < Params.Count - 1; i++) {
            sb.Append($"{Params[i]}, ");
        }

        if (Params.Count != 0)
            sb.Append($"{Params[^1]}");
        sb.Append(')');
        //sb.Append("->"+ReturnType);
        return sb.ToString();
    }
}

public readonly struct FuncCandidate(string name, List<CactusType> parameters, CactusType? retType = null) {
    public string Name { get; } = name;
    public List<CactusType> Params { get; } = parameters;
    public CactusType? ReturnType { get; } = retType;
}

//*/