namespace CactusLang.Model.Types;

public class TemplateType : CactusType{
    public override string Name { get; }
    public override int Size => -1;
    
    
    public override bool CanImplicitCast(CactusType target) {
        throw new NotImplementedException();
    }
}