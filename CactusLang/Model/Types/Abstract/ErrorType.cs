using CactusLang.Util;

namespace CactusLang.Model.Types.Abstract;

public class ErrorType : CactusType {
    private ErrorType() { }
    public override string Name => "error";
    public override int Size => 0;
    public override bool IsAbstract => true;
    public static ErrorType ERROR { get; } = new();
    public override CactusType GetPointer() => ERROR;
    
    public override bool CanImplicitCast(CactusType target) => false;
}