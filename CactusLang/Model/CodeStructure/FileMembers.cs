using CactusLang.Model.CodeStructure.Entities;
using CactusLang.Model.Symbols;

namespace CactusLang.Model.CodeStructure;

public class FileFunction(MethodSymbol symbol, CactusFile cactusFile) : CactusMethod(cactusFile, symbol, cactusFile);

public class FileVariable(FieldSymbol symbol, CactusFile cactusFile) : CactusField(symbol, cactusFile) {
    public CactusFile CactusFile { get; } = cactusFile;
}