using CactusLang.Model.Types.Abstract;
using CactusLang.Util;

namespace CactusLang.Model.Types;

public abstract class CactusType : IHaveName {
    public abstract string Name { get; }
    public abstract int Size { get; }
    
    #region Attributes
    /// <summary>
    /// Defines whether you can instantiate this type, or not
    /// </summary>
    public virtual bool IsAbstract => false;
    public virtual bool IsNumber => false;
    public virtual bool IsInteger => false;
    public virtual bool IsUnsigned=> false;
    public virtual bool CanCompare => false;
    public virtual bool CanEqual => false;
    public virtual bool IsFloat => false;
    
    #endregion

    public virtual CactusType GetPointer() => new PointerType(this);


    //public abstract bool CanImplicitCastInto(CactusType superiorType);
    public override string ToString() => Name;
    
    public virtual bool AcceptVarOfThisType(CactusType anotherType) => Equals(anotherType) || anotherType.CanImplicitCast(this);
    /// <summary>
    /// Check, if two types can match each other. If they can, it returns this common type. 
    /// </summary>
    /// <param name="left"></param>
    /// <param name="right"></param>
    /// <returns>The common type ifi it exits, ErrorType.ERROR otherwise.</returns>
    public static CactusType Match(CactusType? left, CactusType? right) {
        if (left is null or ErrorType|| right is null or ErrorType) return ErrorType.ERROR;
        
        if (left.Equals(right) || left.Equals(right.ImplicitCast(left))) return left;

        if (right.Equals(left.ImplicitCast(right))) return right;
        
        return ErrorType.ERROR;
    }

    /// <summary>
    /// Tries to cast the type into the target type. On success, it returns the target, otherwise, ERROR.
    /// </summary>
    /// <param name="target"></param>
    /// <returns></returns>
    public CactusType ImplicitCast(CactusType target) => CanImplicitCast(target) ? target : ErrorType.ERROR;
    
    /// <summary>
    /// Results true, if the current type can be implicitly cast into the target type.
    /// </summary>
    /// <param name="target"></param>
    /// <returns></returns>
    public abstract bool CanImplicitCast(CactusType target);
}