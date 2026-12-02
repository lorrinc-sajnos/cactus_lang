using CactusLang.CodeGeneration;
using CactusLang.Model;
using CactusLang.Model.CodeStructure;
using CactusLang.Model.CodeStructure.Entities;
using CactusLang.Model.CodeStructure.Statements;
using CactusLang.Tags;

namespace CactusLang.CustomTagDll;

public class PrintDebugTag : Tag {
    public const string TagId = "debug_print";
    public override string Id => TagId;


    private int _returnC;

    public PrintDebugTag() {
        _returnC = 0;
    }

    public override void OnReturnStatement(ReturnStatement statement, FileGenerator generator) {
        bool isDebugMode = TagContainer.Global.HasCommonVariable("DEBUG_MODE");
        if (!isDebugMode) return;

        CactusMethod func = statement.CodeBlock.Method;

        string exprStr = "";//ExpressionCodeFactory.Manufacture(statement.Expression, generator.GenState);
        generator.Source.AddLine(
            $"printf(\"[DEBUG]: function {func.Name} returned with:%i\\n\", ({exprStr}));"
            );
    }
}