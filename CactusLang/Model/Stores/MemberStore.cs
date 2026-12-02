using CactusLang.Model.CodeStructure.Entities;
using CactusLang.Model.CodeStructure.Entities.Structs;
using CactusLang.Model.Symbols;

namespace CactusLang.Model.Stores;

public class MemberStore {
    public Store<CactusField> Fields { get; } = new ();
    public MethodStore Methods { get; } = new ();
    public Store<CactusStruct> StructStore { get; } = new ();
    
    #region MemberHolder Interface

    public CactusMethod? GetExactMethod(MethodSymbol id) => Methods.GetExactFunction(id);

    public bool ContainsExactMethod(FuncCandidate id) => Methods.ContainsExactFunction(id);

    public CactusMethod? GetExactMethod(FuncCandidate sign) => Methods.GetExactFunction(sign);

    public CactusMethod? GetMatchingMethod(FuncCandidate id) => Methods.GetMatchingFunction(id);

    public bool ContainsMatchingMethod(FuncCandidate id) => Methods.ContainsMatchingFunction(id);

    public MethodSymbol? GetMatchingId(FuncCandidate signature) => Methods.GetMatchingId(signature);

    public List<CactusMethod> GetMethods() => Methods.GetMethod().ConvertAll(CactusMethod (x) =>x);
    public CactusField? GetField(string name) => Fields.Get(name);

    public List<CactusField> GetFields() => Fields.GetAll();
    
    #endregion
}