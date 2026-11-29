using CactusLang.Model.CodeStructure.Entities.Structs;
using CactusLang.Model.Stores;
using CactusLang.Model.Symbols;
using CactusLang.Model.Types;
using CactusLang.Model.Types.EntityTypes;

namespace CactusLang.Model.CodeStructure.Entities;

public class Interface {
    private readonly List<FieldSignature> _fields;
    private readonly List<MethodSignature> _methods;
    
    public Interface(string id, CactusFile cactusFile) {
        Name = id;
    }

    public string Name { get; }
    
    
}