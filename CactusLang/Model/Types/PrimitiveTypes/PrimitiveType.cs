using CactusLang.Model.Types.Abstract;

namespace CactusLang.Model.Types.PrimitiveTypes;

public abstract class PrimitiveType : CactusType {
    public PrimitiveType(string name, PrimType primType, int size) {
        Name = name;
        Size = size;
        Kind = primType;
    }

    public override string Name { get; }
    public override int Size { get; }
    
    public enum PrimType {
        Float,
        Integer,
        Uint,
        Char,
        Bool,
        Void
    }

    public static readonly BoolType BOOL = new("bool", PrimType.Bool, 1);
    public static readonly VoidType VOID = new("void", PrimType.Void, 0);

    public static void Init() {
        IntegerType.InitInt();
    }

    private static readonly HashSet<PrimitiveType> Primitives = [
        IntegerType.I08, IntegerType.U08, IntegerType.I16, IntegerType.U16, IntegerType.I32, IntegerType.U32,
        IntegerType.I64, IntegerType.U64, 
        
        IntegerType.CH08, IntegerType.CH16, IntegerType.CH32,
        
        FloatType.F32,  FloatType.F64, FloatType.F32,
        
        BOOL, VOID
    ];

    //public static void AddPrimitive(PrimitiveType primType) => Primitives.Add(primType);
    public static HashSet<PrimitiveType> GetPrimitives() => [..Primitives];

    public PrimType Kind { get; }
}

public class BoolType(string name, PrimitiveType.PrimType primType, int size) : PrimitiveType(name, primType, size) {
    public override bool CanImplicitCast(CactusType target) => false;
}
public class VoidType(string name, PrimitiveType.PrimType primType, int size) : PrimitiveType(name, primType, size) {
    public override bool CanImplicitCast(CactusType target) => false;
}