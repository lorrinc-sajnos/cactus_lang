using CactusLang.Model.CodeStructure.CodeBlocks;
using CactusLang.Model.CodeStructure.Expressions;
using CactusLang.Model.Symbols;
using CactusLang.Model.Types;

namespace CactusLang.Model.CodeStructure.Statements;

public class VarDclStatement(CodeBlock codeBlock) : Statement(codeBlock) {
    public CactusType VarType => _variables.First().Variable.Type;

    private List<Body> _variables = new();

    public void AddBody(Body body) => _variables.Add(body);

    public List<Body> GetBodies() => _variables;

    public class Body(VariableSymbol variable, Expression expression) {
        public VariableSymbol Variable { get; } = variable;

        Expression? _expression = expression;
        public bool HasValue => _expression != null;
        public Expression? Value => _expression;

        public Body(VariableSymbol variable) : this(variable, null) { }
    }
}