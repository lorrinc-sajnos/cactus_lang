using CactusLang.Model.CodeStructure.Entities;
using CactusLang.Model.Operators.Unary;
using CactusLang.Model.Types;

namespace CactusLang.Model.Operators.ObjectReferences;

public class FieldReference(IEntity referredStruct, CactusField mField, AccessType accessType) : UnaryOp(Side.RIGHT, mField.Name) {
    public IEntity Referred { get; } = referredStruct;
    public CactusField Field { get; } = mField;

    public override CactusType Evaluate(CactusType val) => Field.Symbol.Type;

    public AccessType AccessType { get; } = accessType;
}