using System.Data.SqlTypes;

namespace CactusLang.Model.Types.PrimitiveTypes;

public class FloatType : NumberType {
    private FloatType(string name, int size) : base(name, PrimType.Float, size) { }
    
    public override bool IsFloat => true;

    public static readonly FloatType F32 = new("f32", 4);
    public static readonly FloatType F64 = new("f64", 8);
    //public static readonly IntegerType F128 = new("f128", PrimType.Float, 16);

    /*
    public override bool CanImplicitCastInto(NumberType superiorType) {
        return superiorType is FloatType && superiorType.Size >= this.Size;
    }*/
    
    public override bool CanImplicitCast(CactusType target) =>
        target switch {
            FloatType floatTarget => floatTarget.Size >= this.Size,
            _ => false
        };
}