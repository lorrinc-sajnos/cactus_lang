using System;
using CactusLang.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CactusLang.Tests.Objects;

[TestClass]
[TestCategory(nameof(SimpleObjects))]
public class SimpleObjects {
    private static string EOL = Environment.NewLine;
	
    [TestMethod]
    public void TestNewKeyword() =>
        CctsAssert.CompileRunMatchStdout(new VirtualSourceFile(
                "hello_world.ccts",
                $$"""
                struct Foo {
                    ch08* data;
                    
                    void print_foo() => print(data);
                }
                
                i32 main() {
                    print("Hello, world!");
                    
                    Foo foo;
                    
                    foo:data = "Hello, world!";
                    foo:print_foo();
                    
                    
                    Foo# foo_obj = new foo;
                    foo_obj.print_foo();
                    
                    return 0;
                    
                    
                }
                void print(ch08* str) $$C=> printf("%s", str);
                """),
            "Hello, world!" + EOL + "Hello, world!" + EOL
        );
    
    
    [TestMethod]
    public void TestImplementation() =>
        CctsAssert.CompileRunMatchStdout(new VirtualSourceFile(
                "hello_world.ccts",
                $$"""
                  struct Foo {
                      ch08* data;
                      
                      void print_foo() => print(data);
                  }

                  i32 main() {
                      print("Hello, world!");
                      
                      Foo foo;
                      
                      foo:data = "Hello, world!";
                      foo:print_foo();
                      
                      
                      Foo# foo_obj = new foo;
                      foo_obj.print_foo();
                      
                      return 0;
                      
                      
                  }
                  void print(ch08* str) $$C=> printf("%s", str);
                  """),
            "Hello, world!" + EOL + "Hello, world!" + EOL
        );
}