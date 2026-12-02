using CactusLang.Model.Operators.ObjectReferences;
using CactusLang.Model.Types;

namespace CactusLang.Model.CodeStructure.Expressions.PrimaryExpressions.ObjectReference;

public class ObjectFieldRefExp(PrimaryExpression objExpression, Operators.ObjectReferences.FieldReference fieldReference) : PrimaryExpression {
    public PrimaryExpression Object { get; } = objExpression;
    public Operators.ObjectReferences.FieldReference FieldReference { get; } = fieldReference;

    public override bool IsLValue() => true;

    public override CactusType GetResultType() => FieldReference.Field!.Type;
}