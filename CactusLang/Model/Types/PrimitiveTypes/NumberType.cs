using CactusLang.Model.Types.Abstract;

namespace CactusLang.Model.Types.PrimitiveTypes;

public abstract class NumberType(string name, PrimitiveType.PrimType primType, int size)
    : PrimitiveType(name, primType, size) {

    public override bool CanCompare => true;
    public override bool CanEqual => true;
    public override bool IsNumber => true;




    /* OLD
    public new bool CanBeUsedAs(CactusType superiorType) {
        if (superiorType is NumberType num)
            return Equals(num) || CanImplicitCastInto(num);
        return base.CanBeUsedAs(superiorType);
    }
    public virtual bool CanImplicitCastInto(NumberType superiorType) => false;
    private static FloatType AsFloat(NumberType type) {
        if (type is FloatType f)
            return f;
        // if (type is IntegerType integer)
        return FloatType.F32;
    }


    public static NumberType? GetCommonFitType(NumberType a, NumberType b) {
        //If one of them is a float, return type will be a float
        if (a.Kind is PrimType.Float || b.Kind is PrimType.Float) {
            var aFloat = AsFloat(a);
            var bFloat = AsFloat(b);
            return aFloat.Size > bFloat.Size ? aFloat : bFloat;
        }

        IntegerType? aInt = a as IntegerType;
        IntegerType? bInt = b as IntegerType;
        if (aInt == null || bInt == null) return null;

        if (!aInt.IsSigned || !bInt.IsSigned) {
            var aSigned = aInt.AsSigned;
            var bSigned = bInt.AsSigned;
            if (aSigned is null || bSigned is null) return null;
            return aSigned.Size > bSigned.Size ? aSigned : bSigned;
        }

        return a.Size > b.Size ? a : b;
    }*/
}