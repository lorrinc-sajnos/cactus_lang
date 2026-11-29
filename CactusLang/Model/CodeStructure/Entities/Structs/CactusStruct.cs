using CactusLang.Model.Stores;
using CactusLang.Model.Symbols;
using CactusLang.Model.Types;
using CactusLang.Model.Types.EntityTypes;

namespace CactusLang.Model.CodeStructure.Entities.Structs;

public class CactusStruct : IEntity {
    public CactusStruct(string id, CactusFile cactusFile) {
        Name = id;
        Fields = new FieldStore<StructField>();
        Methods = new FunctionStore<StructMethod>();
        ParentID = cactusFile.ID;
        StructType = new StructType(this);

        ID = new StructID(this);
    }

    public StructID ID { get; }

    public string Name { get; }
    public FileID ParentID { get; }
    public FieldStore<StructField> Fields { get; }
    public FunctionStore<StructMethod> Methods { get; }

    public StructType StructType { get; }

    #region IEntity Members

    public CactusType MemberType => StructType;
    public CactusMethod? GetExactMethod(FunctionSymbol id) => Methods.GetExactFunction(id);

    public bool ContainsExactMethod(FuncCandidate id) => Methods.ContainsExactFunction(id);

    public CactusMethod? GetExactMethod(FuncCandidate sign) => Methods.GetExactFunction(sign);
    public CactusMethod? GetMatchingMethod(FuncCandidate id) => Methods.GetMatchingFunction(id);

    public bool ContainsMatchingMethod(FuncCandidate id) => Methods.ContainsMatchingFunction(id);

    public FunctionSymbol? GetMatchingId(FuncCandidate signature) => Methods.GetMatchingId(signature);

    public List<CactusMethod> GetMethods() => Methods.GetFunctions().ConvertAll(CactusMethod (f) => f);

    public CactusField? GetField(string name) => Fields.GetField(name);
    public List<CactusField> GetFields() => Fields.GetFields().ConvertAll<CactusField>(f => f);

    #endregion
}

public readonly struct StructID(CactusStruct @struct) : IEquatable<StructID> {
    public FileID FileID { get; } = @struct.ParentID;
    public string Name { get; } = @struct.Name;

    public bool Equals(StructID other) => FileID.Equals(other.FileID) && Name == other.Name;

    public override bool Equals(object? obj) => obj is StructID other && Equals(other);

    public override int GetHashCode() => HashCode.Combine(FileID, Name);

    public static bool operator ==(StructID left, StructID right) => left.Equals(right);

    public static bool operator !=(StructID left, StructID right) => !(left == right);
}