using System.Globalization;
using CactusLang.Model.Types;
using CactusLang.Model.Types.Literals;
using CactusLang.Model.Types.PrimitiveTypes;
using CactusLang.Util;

namespace CactusLang.Model.CodeStructure.Expressions.PrimaryExpressions.LiteralExpressions;

public class FloatLiteralExpr(LiteralFloatType type) : LiteralExpression {
    public FloatLiteralExpr(FloatLiteralValue result) : this(new LiteralFloatType(result)) { }

    public LiteralFloatType Type { get; } = type;
    public override string Value => Type.Value+"";

    public override CactusType GetResultType() => Type;
}