using CactusLang.Model.CodeStructure.Entities;
using CactusLang.Model.Symbols;

namespace CactusLang.Model.CodeStructure;

public class FileFunction(FunctionSymbol symbol, CactusFile cactusFile) : CactusMethod(cactusFile, symbol, cactusFile);

public class FileVariable(VariableSymbol symbol, CactusFile cactusFile) : CactusField(symbol, cactusFile) {
    public CactusFile CactusFile { get; } = cactusFile;
}