using CactusLang.Model.Stores;
using CactusLang.Model.Symbols;
using CactusLang.Model.Types;
using CactusLang.Model.Types.EntityTypes;
using CactusLang.Util;

namespace CactusLang.Model.CodeStructure.Entities.Structs;

public class CactusStruct : IEntity, IHaveName {
    public CactusStruct(string id, CactusFile parent) {
        Name = id;
        Fields = new Store<CactusField>();
        Methods = new MethodStore();
        ParentSymbol = parent.Symbol;
        Parent = parent;
        StructType = new StructType(this);

        ID = new StructID(this);
    }

    public StructID ID { get; }

    public IEntity? Parent { get; }
    public string Name { get; }
    public FileSymbol ParentSymbol { get; }
    public Store<CactusField> Fields { get; }
    public MethodStore Methods { get; }

    public StructType StructType { get; }

    #region IEntity Members

    public CactusType MemberType => StructType;
    public CactusMethod? GetExactMethod(MethodSymbol id) => Methods.GetExactFunction(id);

    public bool ContainsExactMethod(FuncCandidate id) => Methods.ContainsExactFunction(id);

    public CactusMethod? GetExactMethod(FuncCandidate sign) => Methods.GetExactFunction(sign);
    public CactusMethod? GetMatchingMethod(FuncCandidate id) => Methods.GetMatchingFunction(id);

    public bool ContainsMatchingMethod(FuncCandidate id) => Methods.ContainsMatchingFunction(id);

    public MethodSymbol? GetMatchingId(FuncCandidate signature) => Methods.GetMatchingId(signature);

    public List<CactusMethod> GetMethods() => Methods.GetMethod().ConvertAll(CactusMethod (f) => f);

    public CactusField? GetField(string name) => Fields.Get(name);
    public List<CactusField> GetFields() => Fields.GetAll().ConvertAll<CactusField>(f => f);

    #endregion
}

public readonly struct StructID(CactusStruct @struct) : IEquatable<StructID> {
    public FileSymbol FileSymbol { get; } = @struct.ParentSymbol;
    public string Name { get; } = @struct.Name;

    public bool Equals(StructID other) => FileSymbol.Equals(other.FileSymbol) && Name == other.Name;

    public override bool Equals(object? obj) => obj is StructID other && Equals(other);

    public override int GetHashCode() => HashCode.Combine(FileSymbol, Name);

    public static bool operator ==(StructID left, StructID right) => left.Equals(right);

    public static bool operator !=(StructID left, StructID right) => !(left == right);
}