using CactusLang.Model.CodeStructure.CodeBlocks;
using CactusLang.Model.CodeStructure.Expressions;
using CactusLang.Model.Types;

namespace CactusLang.Model.CodeStructure.Statements;

public class ReturnStatement(CodeBlock codeBlock, Expression expression) : Statement(codeBlock) {
    public Expression Expression { get; } = expression;

    public CactusType ReturnType => Expression.GetResultType();
}