using System.Numerics;
using CactusLang.Model.Types.PrimitiveTypes;
using CactusLang.Util;

namespace CactusLang.Model.Types.Literals;

/// <summary>
/// This is the type of Integer literals. These are necessary, because literals value may vary when assigning, ie. '2' can be used as u08 and i08.
/// </summary>
public class LiteralIntegerType : IntegerType {
    private List<CactusType> _canBeUsedAs;

    public BigInteger Value { get; }
    public override string Name => $"litint[{Value}]";
    
    public const char FLOAT_POSTFIX_SINGLE = 'f';
    public const char FLOAT_POSTFIX_DOUBLE = 'd';

    public const string INT_PREFIX_BIN = "0b";
    public const string INT_PREFIX_HEX = "0x";
    public const string INT_PREFIX_OCT = "0o";

    public LiteralIntegerType(BigInteger value, string? sign) : base("Integer", PrimType.Integer, -1) {
        if (sign is "-")
            value *= -1;
        Value = value;
        _canBeUsedAs = IntegerParser.GetLiteralTypes(value);
    }

    public new bool CanBeUsedAs(CactusType superiorType) {
        if (superiorType is not LiteralIntegerType intType) return false;
        
        return intType.LowerBound <= Value && Value <= intType.UpperBound;
    }
    
    //Maybe slow but it runs
    public override bool CanImplicitCastInto(NumberType numberType) {
        return _canBeUsedAs.Any(possibleType => possibleType.CanBeUsedAs(numberType));
    }
}