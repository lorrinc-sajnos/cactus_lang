using CactusLang.Model.Holders;
using CactusLang.Model.Symbols;
using CactusLang.Model.Types;

namespace CactusLang.Model.CodeStructure.Entities;

public interface IEntity : IFieldHolder<CactusField> {
    public string Name { get; }

    public FileID ParentID { get; }

    public CactusType MemberType { get; }
    
    
    public CactusMethod? GetExactMethod(FunctionSymbol id);
    public bool ContainsExactMethod(FuncCandidate id);

    public CactusMethod? GetExactMethod(FuncCandidate sign);

    public CactusMethod? GetMatchingMethod(FuncCandidate id);

    public bool ContainsMatchingMethod(FuncCandidate id);
    public FunctionSymbol? GetMatchingId(FuncCandidate signature);

    public List<CactusMethod> GetMethods();
}