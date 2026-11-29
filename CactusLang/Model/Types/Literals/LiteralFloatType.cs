using CactusLang.Model.Types.PrimitiveTypes;
using CactusLang.Util;

namespace CactusLang.Model.Types.Literals;

public class LiteralFloatType(FloatLiteralValue val)
    : NumberType("Literal " + val.Value, PrimType.Float, -1) {
    public double Value { get; } = val.Value;
    public override string Name => $"Literal Floating Number ({Value})";

    public const char FLOAT_POSTFIX_SINGLE = 'f';
    public const char FLOAT_POSTFIX_DOUBLE = 'd';



    //Maybe slow but it runs
    public override bool CanImplicitCastInto(NumberType numberType) {
        if (numberType.Kind != PrimType.Float)
            return false;

        return numberType.Size >= this.Size;
    }
}