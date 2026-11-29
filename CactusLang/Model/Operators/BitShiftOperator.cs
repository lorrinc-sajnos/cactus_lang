using CactusLang.Model.Types;
using CactusLang.Model.Types.Abstract;
using CactusLang.Model.Types.PrimitiveTypes;

namespace CactusLang.Model.Operators;

public class BitShiftOperator(string format, Operator.OperatorLvl level) : Operator(format, level) {
    public override CactusType GetResultType(CactusType valToShift, CactusType shiftCount) {
        if (
            valToShift is not NumberType numToShift || shiftCount is not NumberType shiftNum ||
            numToShift.Kind != PrimitiveType.PrimType.Integer ||
            shiftNum.Kind != PrimitiveType.PrimType.Integer
        ) {
            return ErrorType.ERROR;
        }
        return valToShift;
    }
}