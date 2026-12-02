using CactusLang.Model.Types;
using CactusLang.Model.Types.Abstract;
using CactusLang.Model.Types.PrimitiveTypes;

namespace CactusLang.Model.Operators;

public class NumberOperator(string format, Operator.OperatorLvl level) : Operator(format, level) {
    public override CactusType GetResultType(CactusType lhs, CactusType rhs) {
        var common = CactusType.Match(lhs, rhs);
        return common.IsNumber ? common : ErrorType.ERROR;
    }
}