using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CactusLang.Tests;

[TestClass]
[TestCategory(nameof(Structs))]
public class Structs {
    [TestMethod]
    public void SimpleStruct() =>
        CctsAssert.CompileRunMatchStdout(new VirtualSourceFile(
                "structs/simple/simple.ccts",
                """
                struct Foo {
                    i32 num;
                }

                i32 main() {
                    print("Hello, world!");
                    Foo foo;
                    foo:num = 123;
                    print_i32(foo:num);
                    return 0;
                }
                void print(ch08* str) $$C=> printf("%s", str);
                void print_i32(i32 num) $$C=> printf("%d", num);
                """),
            "Hello, world!"
        );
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