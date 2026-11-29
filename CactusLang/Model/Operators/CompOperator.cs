using CactusLang.Model.Types;
using CactusLang.Model.Types.Abstract;
using CactusLang.Model.Types.PrimitiveTypes;

namespace CactusLang.Model.Operators;

public class CompOperator : Operator {
    public CompOperator(string format, OperatorLvl level) : base(format, level) { }

    public override CactusType GetResultType(CactusType lhs, CactusType rhs) {
        if(lhs is not NumberType  || rhs is not NumberType){
            if (lhs.Equals(rhs))
                return PrimitiveType.BOOL;
            return ErrorType.ERROR;
        }
        
        if (lhs.CanBeUsedAs(rhs) || rhs.CanBeUsedAs(lhs))
            return PrimitiveType.BOOL;
        return ErrorType.ERROR;
    }
}