using CactusLang.Model.CodeStructure.Entities;
using CactusLang.Model.Operators.Unary;
using CactusLang.Model.Symbols;
using CactusLang.Model.Types;

namespace CactusLang.Model.Operators.ObjectReferences;

public class MethodCall(IEntity referred, CactusMethod method, AccessType accType)
    : UnaryOp(Side.RIGHT, method.Name) {
    public IEntity Referred { get; } = referred;

    public CactusMethod Method { get; } = method;
    
    public CactusType ReturnType => Method.ReturnType;

    public override CactusType Evaluate(CactusType val) => ReturnType;

    public AccessType Access { get; } = accType;
}