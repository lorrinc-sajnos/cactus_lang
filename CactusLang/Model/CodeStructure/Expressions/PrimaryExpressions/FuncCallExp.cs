using CactusLang.Model.CodeStructure.Entities;
using CactusLang.Model.Symbols;
using CactusLang.Model.Types;

namespace CactusLang.Model.CodeStructure.Expressions.PrimaryExpressions;

public class FuncCallExp(CactusMethod method, List<Expression> parameters) : PrimaryExpression {
    public CactusMethod Method { get; } = method;

    public List<Expression> GetParameters() => parameters;

    public override bool IsLValue() => false;

    public override CactusType GetResultType() => Method.ReturnType;

    public override string ToString() =>  $"{Method}({string.Join(", ", GetParameters)})<{Method.ReturnType}>";
}