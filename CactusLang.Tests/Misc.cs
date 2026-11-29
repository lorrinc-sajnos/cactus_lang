using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CactusLang.Tests;

[TestClass]
[TestCategory(nameof(Misc))]
public class Misc {
    [TestMethod]
    public void WrongOperatorTypes() =>
        CctsAssert.CompileRunMatchStdout(new VirtualSourceFile(
                "misc.ccts",
                """
                i32 main() {
                    print("Hello, world!");
                    
                    i32 abc = true + "asdf";
                    
                    return 0;
                }
                void print(ch08* str) $$C=> printf("%s", str);
                """),
            "Hello, world!"
        );
}