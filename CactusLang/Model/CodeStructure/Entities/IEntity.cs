using CactusLang.Model.Holders;
using CactusLang.Model.Symbols;
using CactusLang.Model.Types;

namespace CactusLang.Model.CodeStructure.Entities;

public interface IEntity : IFieldHolder<CactusField> {
    public IEntity? Parent { get; }
    public string Name { get; }

    public FileSymbol ParentSymbol { get; }

    public CactusType MemberType { get; }
    
    
    public CactusMethod? GetExactMethod(MethodSymbol id);
    public bool ContainsExactMethod(FuncCandidate id);

    public CactusMethod? GetExactMethod(FuncCandidate sign);

    public CactusMethod? GetMatchingMethod(FuncCandidate id);

    public bool ContainsMatchingMethod(FuncCandidate id);
    public MethodSymbol? GetMatchingId(FuncCandidate signature);

    public List<CactusMethod> GetMethods();
}