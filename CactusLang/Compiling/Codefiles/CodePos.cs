using CactusLang.Model.Symbols;

namespace CactusLang.Compiling.Codefiles;

public struct CodePos(FileSymbol fileSymbol, int line, int column) {
    public FileSymbol FileSymbol { get; private set; } = fileSymbol;
    public int Line { get; private set; } = line;
    public int Column { get; private set; } = column;
    public override string ToString() => $"{FileSymbol}|{Line}:{Column}";
}