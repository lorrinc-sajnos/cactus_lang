using System;
using CactusLang.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CactusLang.Tests;

[TestClass]
[TestCategory("HelloWorld")]
public class HelloWorldTest {
	
	[TestMethod]
	public void TestHelloWorld() =>
		CctsAssert.CompileRunMatchStdout(
			new CactusGrove("../../../../ccts_lang/test_files/hello_world/hello_world.ccts"),
			"Hello, world!"+Environment.NewLine
		);
	[TestMethod]
	public void TestHelloWorldVirtualFile() =>
		CctsAssert.CompileRunMatchStdout(new VirtualSourceFile(
				"hello_world/hello_world.ccts",
				"""
				i32 main() {
				    print("Hello, world!");
				    
				    return 0;
				}
				void print(ch08* str) $$C=> printf("%s", str);
				"""),
			"Hello, world!"
		);
	
	
	[TestMethod]
	public void SanityTest() =>
		CctsAssert.CompileRunMatchStdout(new VirtualSourceFile(
				"sanity_check/main.ccts",
				"""
				i32 function(i32 foo) {
					return foo - 12;
				}
				
				i32 main() {
				    println("Hello, world!");
				    
				    i32 num = 555;
				    i32 an_num = 123;
				    
				    i32 result = num + an_num;
				    
				    println(result);
				    
				    i32 call_fn = function(222);
				    println(call_fn);
				    
				    u64 big_num = 0xFFFFFFFFFF;
				    f32 float_num = 0.1234f;
				    
				    return 0;
				}
				//Function overloading
				void println(ch08* str) $$C=> printf("%s\n", str);
				void println(i32 num) $$C=> printf("%d\n", num);
				"""),
			"Hello, world!"
		);
}