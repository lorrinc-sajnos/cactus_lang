using CactusLang.Model.Symbols;
using CactusLang.Model.Types;

namespace CactusLang.Model.CodeStructure.Expressions.PrimaryExpressions;

public class FieldReference(FieldSymbol field) : PrimaryExpression {
    public FieldSymbol Field { get; } = field;
    public string  VarName => Field.Name;

    public override bool IsLValue() => true;

    public override CactusType GetResultType() => Field.Type;

    public override string ToString() => $"{Field.Name}<{Field.Type}>";
}