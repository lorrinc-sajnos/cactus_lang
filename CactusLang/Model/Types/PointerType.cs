using CactusLang.Model.Types.Abstract;
using CactusLang.Model.Types.PrimitiveTypes;

namespace CactusLang.Model.Types;

public class PointerType : CactusType {
    public CactusType PointsTo { get; }

    internal PointerType(CactusType pointsTo) {
        PointsTo = pointsTo;
    }

    public override int Size => IntegerType.U64.Size;
    public override bool CanImplicitCast(CactusType target) =>
        target switch {
            PointerType ptrType => PointsTo.CanImplicitCast(ptrType.PointsTo),
            _ => false
        };

    public override string Name => $"{PointsTo.Name}*";

    public static CactusType CreatePointer(CactusType pointsTo, int level) {
        if (pointsTo is ErrorType)
            return ErrorType.ERROR;
        
        PointerType previous = (PointerType)pointsTo.GetPointer();

        for (int i = 0; i < level -1 ; i++) {
            previous = (PointerType)previous.GetPointer();
        }
        return previous;
    }

    public override bool Equals(object? obj) {
        if (obj is PointerType other) {
            return PointsTo.Equals(other.PointsTo);
        }

        return false;
    }

    public override int GetHashCode() => PointsTo.GetHashCode();
}