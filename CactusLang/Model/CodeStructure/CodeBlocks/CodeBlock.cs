using CactusLang.Model.CodeStructure.Entities;
using CactusLang.Model.CodeStructure.Statements;

namespace CactusLang.Model.CodeStructure.CodeBlocks;

public class CodeBlock(Entities.CactusMethod parentMethod) {
    private readonly List<Statement> _statements = [];
    public Entities.CactusMethod Method { get; private set; } = parentMethod;
    public virtual List<Statement> Statements => _statements;

    public virtual void AddStatement(Statement statement) => _statements.Add(statement);
}