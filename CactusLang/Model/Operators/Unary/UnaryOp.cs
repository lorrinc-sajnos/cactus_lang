using CactusLang.Model.Types;
using CactusLang.Model.Types.PrimitiveTypes;

namespace CactusLang.Model.Operators.Unary;

public abstract class UnaryOp {
    public enum Side {
        LEFT,
        RIGHT
    }

    private string _id;

    public string GetId() => _id;
    public Side _side;
    public Side OpSide => _side;

    public static UnaryOp GetLeftById(string id) => _LeftUnaryOp[id];
    public static UnaryOp GetRightById(string id) => _RightUnaryOp[id];

    private static readonly Dictionary<string, UnaryOp> _LeftUnaryOp = new();
    private static readonly Dictionary<string, UnaryOp> _RightUnaryOp = new();

    protected UnaryOp(Side side, string format) {
        _id = format;
        _side = side;
        if (side == Side.LEFT)
            _LeftUnaryOp[format] = this;
        else if (side == Side.RIGHT)
            _RightUnaryOp[format] = this;
    }

    public abstract CactusType Evaluate(CactusType val);

    public static readonly PrimitiveUnaryOp PRE_INC = new PrimitiveUnaryOp(Side.LEFT, "++", t => t is NumberType);
    public static readonly PrimitiveUnaryOp PRE_DCR = new PrimitiveUnaryOp(Side.LEFT, "--", t => t is NumberType);
    public static readonly PrimitiveUnaryOp POST_INC = new PrimitiveUnaryOp(Side.RIGHT, "++", t => t is NumberType);
    public static readonly PrimitiveUnaryOp POST_DCR = new PrimitiveUnaryOp(Side.RIGHT, "--", t => t is NumberType);

    public static readonly PrimitiveUnaryOp BOOL_NOT =
        new PrimitiveUnaryOp(Side.LEFT, "!", t => t.Kind == PrimitiveType.PrimType.Bool);

    public static readonly PrimitiveUnaryOp BIT_NOT = new PrimitiveUnaryOp(Side.LEFT, "^",
        t => t is { Kind: PrimitiveType.PrimType.Integer });

    public static readonly AddressOperator ADDRESS = new AddressOperator();
    public static readonly DereferenceOperator DEREFERENCE = new DereferenceOperator();

    public override string ToString() => _id;
}