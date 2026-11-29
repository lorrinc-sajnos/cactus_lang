using CactusLang.Model.Types;
using CactusLang.Model.Types.Abstract;
using CactusLang.Model.Types.PrimitiveTypes;

namespace CactusLang.Model.Operators;

public class NumberOperator(string format, Operator.OperatorLvl level) : Operator(format, level) {
    public override CactusType GetResultType(CactusType lhs, CactusType rhs) {
        if (lhs is not NumberType numA || rhs is not NumberType numB) return ErrorType.ERROR;
        var common = NumberType.GetCommonFitType(numA, numB);

        return common is null ? ErrorType.ERROR : common;
    }
}