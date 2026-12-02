using CactusLang.Model.Types;
using CactusLang.Model.Types.Abstract;
using CactusLang.Model.Types.PrimitiveTypes;

namespace CactusLang.Model.Operators;

public class CompOperator : Operator {
    public CompOperator(string format, OperatorLvl level) : base(format, level) {
    }

    public override CactusType GetResultType(CactusType lhs, CactusType rhs) =>
        lhs.CanCompare && rhs.CanCompare ? PrimitiveType.BOOL : ErrorType.ERROR;
}