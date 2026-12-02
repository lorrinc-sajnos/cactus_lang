using CactusLang.Model.Types;
using CactusLang.Model.Types.Abstract;
using CactusLang.Model.Types.PrimitiveTypes;

namespace CactusLang.Model.Operators;

public class AssignmentOperator(string format) : Operator(format, OperatorLvl.Assignment) {
    public override CactusType GetResultType(CactusType lhs, CactusType rhs) {
        if (lhs.AcceptVarOfThisType(rhs))
            return PrimitiveType.VOID;
        
        return ErrorType.ERROR;
    }
}