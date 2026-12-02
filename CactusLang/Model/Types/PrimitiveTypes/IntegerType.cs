using System.Diagnostics;
using System.Numerics;
using CactusLang.Model.Types.Literals;
using INT = System.Numerics.BigInteger;


namespace CactusLang.Model.Types.PrimitiveTypes;

public class IntegerType : NumberType {
    public bool IsSigned { get; }

    public override bool IsInteger => true;


    internal IntegerType(string id, PrimType kind, int size, long lower = 0x00, ulong upper = 0x00)
        : base(id, kind, size) {
        LowerBound = lower;
        UpperBound = upper;
        IsSigned = LowerBound < 0;

        if (IsSigned)
            AsSigned = this;
    }

    public INT LowerBound { get;  }
    public INT UpperBound { get; }
    public override bool IsUnsigned => !IsSigned;

    public IntegerType? AsSigned { get; private set; }
  
    public override bool CanImplicitCast(CactusType target) =>
        target switch {
            IntegerType intTarget =>
                intTarget.LowerBound <= this.LowerBound
                && this.UpperBound <= intTarget.UpperBound
                && intTarget.Size >= this.Size,
            FloatType => true,
            _ => false
        };
    
    #region Primitives

    //new HashSet<CctsPrimitive>(primitives);
    internal static void InitInt() { }

    //Integer types
    public static readonly IntegerType I08 = new("i08", PrimType.Integer, 1, -128, 127);
    public static readonly IntegerType I16 = new("i16", PrimType.Integer, 2, -32768, 32767);
    public static readonly IntegerType I32 = new("i32", PrimType.Integer, 4, -2147483648, 2147483647);

    public static readonly IntegerType I64 = new("i64", PrimType.Integer, 8, -9223372036854775807L,
        9223372036854775807L);

    public static readonly IntegerType U08 = new("u08", PrimType.Uint, 1);
    public static readonly IntegerType U16 = new("u16", PrimType.Uint, 2);
    public static readonly IntegerType U32 = new("u32", PrimType.Uint, 4);
    public static readonly IntegerType U64 = new("u64", PrimType.Uint, 8);

    //Charater types
    public static readonly IntegerType CH08 = new("ch08", PrimType.Char, 1);
    public static readonly IntegerType CH16 = new("ch16", PrimType.Char, 2);
    public static readonly IntegerType CH32 = new("ch32", PrimType.Char, 4);

    #endregion
}