using CactusLang.Compiling.Codefiles;
using CactusLang.Model.CodeStructure;
using CactusLang.Model.CodeStructure.Entities;
using CactusLang.Model.CodeStructure.Entities.Structs;
using CactusLang.Model.Stores;
using CactusLang.Model.Symbols;
using CactusLang.Model.Types;
using CactusLang.Semantics;
using CactusLang.Semantics.Errors;
using CactusLang.Tags;

namespace CactusLang.Model;

public class CactusFile : IEntity {
    private CactusFile(CactusGrove grove, SourceFile source) {
        SourceFile = source;
        Symbol = FileSymbol.FromAbsolutePathDcl(source.Path,grove);
        Filename = source.Path;
        Grove = grove;

        IncludeManager = new(this);
        ErrorHandler = new(this);
    }

    public static CactusFile CreateAndAddFile(CactusGrove grove, SourceFile source) {
        var file = new CactusFile(grove, source);
        grove.AddFile(file);
        return file;
    }

    public SourceFile SourceFile { get; }
    public FileSymbol Symbol { get; }
    public string Filename { get; }
    public CactusGrove Grove { get; }
    
    public Store<CactusField> Fields { get; } = new ();
    public MethodStore Methods { get; } = new ();
    public IncludeManager IncludeManager { get; }
    public Store<CactusStruct> StructStore { get; } = new ();
    
    public TagContainer TagContainer { get; } = new ();

    public ErrorHandler ErrorHandler { get; }
    
    
    public void AddTags(List<Tag> tagList) {
        foreach (var tag in tagList) {
            tag.OnDeclared(this);
        }
        TagContainer.AddTags(tagList);
    }
    
    public bool HasErrors() => ErrorHandler.HasErrors();
    
    #region MemberHolder Interface

    public CactusMethod? GetExactMethod(MethodSymbol id) => Methods.GetExactFunction(id);

    public bool ContainsExactMethod(FuncCandidate id) => Methods.ContainsExactFunction(id);

    public CactusMethod? GetExactMethod(FuncCandidate sign) => Methods.GetExactFunction(sign);

    public CactusMethod? GetMatchingMethod(FuncCandidate id) => Methods.GetMatchingFunction(id);

    public bool ContainsMatchingMethod(FuncCandidate id) => Methods.ContainsMatchingFunction(id);

    public MethodSymbol? GetMatchingId(FuncCandidate signature) => Methods.GetMatchingId(signature);

    public List<CactusMethod> GetMethods() => Methods.GetMethod().ConvertAll(CactusMethod (x) =>x);
    public CactusField? GetField(string name) => Fields.Get(name);

    public List<CactusField> GetFields() => Fields.GetAll().ConvertAll(CactusField (x) =>x);
    
    #endregion

    public IEntity? Parent => null;
    public string Name => Filename;

    public FileSymbol ParentSymbol => throw new NotImplementedException();

    public CactusType MemberType => throw new NotImplementedException();

}