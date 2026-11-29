using CactusLang.Model.Types;
using CactusLang.Model.Types.Abstract;
using CactusLang.Model.Types.PrimitiveTypes;

namespace CactusLang.Model.Operators.Unary;

public class PrimitiveUnaryOp(UnaryOp.Side side, string format, Func<PrimitiveType, bool> check) 
    : UnaryOp(side, format) {
    
    public override CactusType Evaluate(CactusType val) {
        if (val is not IntegerType prim)
            return ErrorType.ERROR;

        //If fails check
        if (!check(prim))
            return ErrorType.ERROR;
        
        return prim;
    }
}