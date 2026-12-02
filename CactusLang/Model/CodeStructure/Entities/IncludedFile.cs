using CactusLang.Model.Symbols;
using CactusLang.Model.Types;

namespace CactusLang.Model.CodeStructure.Entities.IncludedFiles;

public class IncludedFile : IEntity {
    public CactusFile CactusFile { get; }
    public CactusFile ParentFile { get; }
    public string Alias { get; }
    public IEntity? Parent { get; }
    public string Name => Alias;
    public FileSymbol ParentSymbol => ParentFile.Symbol;

    public IncludedFile(CactusFile includedFile, string alias, CactusFile parentFile) {
        CactusFile = includedFile;
        ParentFile = parentFile;
        Parent = parentFile;
        Alias = alias;
        MemberType = new Type(this);
    }

    public CactusType MemberType { get; }

    public class Type(IncludedFile parent) : CactusType {
        public IncludedFile Parent { get; } = parent;
        public override string Name => Parent.Name;

        public override int Size => -100;
        public override bool IsAbstract => true;
        public override bool CanImplicitCast(CactusType target) => false;
    }


    public CactusMethod? GetExactMethod(MethodSymbol id) => CactusFile.GetExactMethod(id);

    public bool ContainsExactMethod(FuncCandidate id) => CactusFile.ContainsExactMethod(id);

    public CactusMethod? GetExactMethod(FuncCandidate sign) => CactusFile.GetExactMethod(sign);

    public CactusMethod? GetMatchingMethod(FuncCandidate id) => CactusFile.GetMatchingMethod(id);

    public bool ContainsMatchingMethod(FuncCandidate id) => CactusFile.ContainsMatchingMethod(id);

    public MethodSymbol? GetMatchingId(FuncCandidate signature) => CactusFile.GetMatchingId(signature);
    public List<CactusMethod> GetMethods() => CactusFile.GetMethods();

    public CactusField? GetField(string name) => CactusFile.GetField(name);

    public List<CactusField> GetFields() => CactusFile.GetFields();

    public IEntity? GetStruct(string name) => CactusFile.StructStore.Get(name);
}