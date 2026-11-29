using CactusLang.Model.CodeStructure.CodeBlocks;
using CactusLang.Tags;

namespace CactusLang.Model.CodeStructure.Statements;

public abstract class Statement(CodeBlock parentBlock) {
    public CodeBlock CodeBlock { get; } = parentBlock;

    public TagContainer TagContainer { get; private set; } = new();
}