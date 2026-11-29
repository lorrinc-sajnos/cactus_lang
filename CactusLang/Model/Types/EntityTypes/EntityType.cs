using CactusLang.Model.CodeStructure.Entities;

namespace CactusLang.Model.Types.EntityTypes;

public abstract class EntityType(IEntity entity) : CactusType {
	public IEntity Entity { get; protected set; } = entity;

	public override string Name => Entity.Name;

	//public override int Size => -999; //TODO C generálás alapján kiszámolni...

	//public bool CanImplicitCastInto(CactusType other);

	//public override string CName => Parent.ParentID.CPrefix + Parent.Name;
}