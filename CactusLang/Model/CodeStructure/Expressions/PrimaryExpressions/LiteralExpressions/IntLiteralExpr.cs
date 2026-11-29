using System.Numerics;
using CactusLang.Model.Types;
using CactusLang.Model.Types.Literals;

namespace CactusLang.Model.CodeStructure.Expressions.PrimaryExpressions.LiteralExpressions;

public class IntLiteralExpr(LiteralIntegerType type) : LiteralExpression {
    public LiteralIntegerType Type { get; } = type;
    public override string Value => Type.Value.ToString();

    public override CactusType GetResultType() => Type;

}