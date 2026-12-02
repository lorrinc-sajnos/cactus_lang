using CactusLang.Model.CodeStructure;
using CactusLang.Model.CodeStructure.Entities;
using CactusLang.Model.Symbols;
using CactusLang.Model.Types;
using CactusLang.Util;

namespace CactusLang.Model.Scopes;

public class Scope {
    private List<Scope> _children;

    private OrderedDictionary<string, VariableSymbol> _variables;

    protected Scope() : this(null) { }

    private Scope(Scope parent) {
        Parent = parent;
        _children = new();
        _variables = new();
    }

    public Scope CreateChild() => AddChild(new Scope(this));

    public Scope AddChild(Scope child) {
        _children.Add(child);
        child.Parent = this;
        return child;
    }

    public Scope Parent { get; private set; }

    public virtual VariableSymbol? GetVariable(string id) {
        if (_variables.ContainsKey(id))
            return _variables[id];
        if (Parent != null)
            return Parent.GetVariable(id);
        return null;
        //throw new Exception($"Variable {id} does not exist.");
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="field"></param>
    /// <returns>True, if a new variable was added.</returns>
    public bool AddVariable(VariableSymbol field) {
        if (_variables.ContainsKey(field.Name)) {
            return false;
        }

        _variables.Add(field.Name, field);
        return true;
    }

    /// <summary>
    /// Gets the function that matches the candidate
    /// </summary>
    /// <param name="signature"></param>
    /// <param name="cand"></param>
    /// <returns></returns>
    public virtual CactusMethod? GetMatchingFunction(FuncCandidate cand) => Parent.GetMatchingFunction(cand);

    public virtual int GetScopeDepth() {
        return Parent.GetScopeDepth() + 1;
    }

    public virtual CactusType? GetTypeFromCode(string rawCode) => Parent.GetTypeFromCode(rawCode);

    public virtual CactusType GetType(GrammarParser.TypeContext type) => Parent.GetType(type);
}