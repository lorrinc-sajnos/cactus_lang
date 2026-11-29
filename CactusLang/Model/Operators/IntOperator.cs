using CactusLang.Model.Types;
using CactusLang.Model.Types.Abstract;
using CactusLang.Model.Types.PrimitiveTypes;

namespace CactusLang.Model.Operators;

public class IntOperator(string format, Operator.OperatorLvl level) : Operator(format, level) {
    public override CactusType GetResultType(CactusType lhs, CactusType rhs) {
        if(lhs is not NumberType leftNum  || rhs is not NumberType rightNum) 
            return  ErrorType.ERROR;
        if (leftNum.Kind != PrimitiveType.PrimType.Integer || rightNum.Kind != PrimitiveType.PrimType.Integer)
            return ErrorType.ERROR;
        
        var common = NumberType.GetCommonFitType(leftNum, rightNum);
        if (common is null) 
            return  ErrorType.ERROR;
        return common;
    }
}