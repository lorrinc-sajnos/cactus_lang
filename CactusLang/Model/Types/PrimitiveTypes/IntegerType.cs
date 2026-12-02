using System.Diagnostics;
using System.Numerics;
using CactusLang.Model.Types.Literals;
using INT = System.Numerics.BigInteger;


namespace CactusLang.Model.Types.PrimitiveTypes;

public class IntegerType : NumberType {
    private static bool _hasBeenInitialized = false;

    private readonly HashSet<IntegerType> _subset;

    public override bool CanImplicitCast(CactusType target) =>
        target switch {
            IntegerType intTarget =>
                intTarget.LowerBound <= this.LowerBound
                && intTarget.UpperBound <= this.UpperBound
                && intTarget.Size >= this.Size,
            FloatType => true,
            _ => false
        };

    /*
    public override bool CanImplicitCastInto(NumberType superiorType) {
        if (superiorType is IntegerType superiorPrim) {
            return (superiorPrim._subset.Contains(this) || Equals(superiorPrim));
        }

        if (superiorType is LiteralIntegerType superiorInt) {
            return superiorInt.CanBeUsedAs(this);
        }

        return false;
    }*/

    public override bool IsUnsigned => !IsSigned;
    public bool IsSigned { get; }

    public override bool IsInteger => true;


    internal IntegerType(string id, PrimType kind, int size, long lower = 0x00, ulong upper = 0x00)
        : base(id, kind, size) {
        _subset = new HashSet<IntegerType>();

        LowerBound = lower;
        UpperBound = upper;
        IsSigned = LowerBound < 0;

        if (IsSigned)
            AsSigned = this;
    }

    private void Includes(IntegerType type) {
        _subset.Add(type);
        _subset.UnionWith(type._subset);
    }


    public INT LowerBound { get; private set; }
    public INT UpperBound { get; private set; }

    public IntegerType? AsSigned { get; private set; }

    #region Primitives

    //new HashSet<CctsPrimitive>(primitives);
    internal static void InitInt() {
        if (_hasBeenInitialized) return;
        _hasBeenInitialized = true;

        I16.Includes(I08);
        I16.Includes(U08);
        U16.Includes(U08);

        I32.Includes(I16);
        I32.Includes(U16);
        U32.Includes(U16);

        I64.Includes(I32);
        I64.Includes(U32);
        U64.Includes(U32);

        CH16.Includes(CH08);
        CH32.Includes(CH16);

        U08.AsSigned = I16;
        U16.AsSigned = I32;
        U32.AsSigned = I64;

        Console.WriteLine("INIT COMPLETE! :)");
    }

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