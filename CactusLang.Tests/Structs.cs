using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CactusLang.Tests;

[TestClass]
[TestCategory(nameof(Structs))]
public class Structs {
    [TestMethod]
    public void GlobalStructVariable() =>
        CctsAssert.CompileRunMatchStdout(new VirtualSourceFile(
                "misc.ccts",
                """
                struct Foo {
                    i32 num;
                }
                
                Foo global_foo;
                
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