using CactusLang.Model.CodeStructure;
using CactusLang.Model.CodeStructure.Entities;
using CactusLang.Model.Symbols;

namespace CactusLang.Model;

public class TemplateMethod : CactusMethod {
    public TemplateMethod(CactusFile cactusFile, MethodSymbol symbol) : base(cactusFile, symbol) {
    }
}