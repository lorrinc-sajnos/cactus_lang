using CactusLang.Model.CodeStructure;
using CactusLang.Model.Symbols;

namespace CactusLang.Model;

public class TemplateFunction : CactusFunction {
    public TemplateFunction(CactusFile cactusFile, MethodSymbol symbol) : base(cactusFile, symbol) {
    }
}