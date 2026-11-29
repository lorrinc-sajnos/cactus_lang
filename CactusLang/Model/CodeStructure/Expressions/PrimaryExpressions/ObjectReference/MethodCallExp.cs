using CactusLang.Model.Operators.ObjectReferences;
using CactusLang.Model.Types;

namespace CactusLang.Model.CodeStructure.Expressions.PrimaryExpressions.ObjectReference;

public class MethodCallExp(PrimaryExpression entityExprExpr, List<Expression> parameters, MethodCall methodCall)
    : PrimaryExpression {
    public PrimaryExpression EntityExpr { get; } = entityExprExpr;

    public MethodCall MethodCall { get; } = methodCall;

    public List<Expression> GetParameters() => parameters;

    public override bool IsLValue() => true;

    public override CactusType GetResultType() => MethodCall.ReturnType;
}