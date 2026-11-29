using CactusLang.Model.Types;
using CactusLang.Model.Types.PrimitiveTypes;

namespace CactusLang.Model.CodeStructure.Expressions.PrimaryExpressions.LiteralExpressions;

public class BoolLiteral(string value) : LiteralExpression {
    public bool BoolValue { get; } = value switch {
        "true" => true,
        "false" => false,
        _ => throw new Exception("Invalid boolean literal")
    };

    public override string Value => BoolValue ? "true" : "false";

    public override CactusType GetResultType() => PrimitiveType.BOOL;
}