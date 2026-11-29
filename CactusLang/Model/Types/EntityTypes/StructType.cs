using CactusLang.Model.CodeStructure.Entities;
using CactusLang.Model.CodeStructure.Entities.Structs;

namespace CactusLang.Model.Types.EntityTypes;

public class StructType(CactusStruct parentStruct) : EntityType(parentStruct) {
    public override string Name { get; }
    public override int Size { get; }
    public CactusStruct Struct { get; } = parentStruct;
    
}