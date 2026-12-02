using CactusLang.Compiling.Codefiles;
using CactusLang.Model.CodeStructure;
using CactusLang.Model.CodeStructure.Entities;
using CactusLang.Model.CodeStructure.Entities.Structs;
using CactusLang.Model.Symbols;
using CactusLang.Model.Types;
using CactusLang.Model.Types.PrimitiveTypes;

namespace CactusLang.Model;

public class CactusGrove {
    public bool CompletedAnalysis { get; private set; }

    public string RootFolder { get; }
    public CactusFile RootFile { get; }
    public string RootFilePath { get; }


    private readonly MethodSymbol _entryPointSymbol;


    public string SrcOutputFolder { get; }
    public string OutputFilePath { get; }

    private readonly Dictionary<FileSymbol, CactusFile> _files;

    public CactusGrove(string rootFilePath) : this(new SourceFile(rootFilePath)) {
    }

    public CactusGrove(SourceFile rootFile) {
        RootFilePath = rootFile.Path;
        RootFolder = Path.GetDirectoryName(RootFilePath)!;


        _files = new Dictionary<FileSymbol, CactusFile>();
        RootFile = CactusFile.CreateAndAddFile(this, rootFile);

        //Default entrypoint: function called main, with 0 args, returning an integer.
        _entryPointSymbol = new MethodSymbol(IntegerType.I32, "main", RootFile);

        SrcOutputFolder = RootFolder;
        OutputFilePath = DefaultOutputName(rootFile.Path);
    }

    public CactusFile? AddFile(CactusFile file) {
        if (_files.ContainsKey(file.Symbol)) throw new NotImplementedException("File already in dict!!!");
        _files.Add(file.Symbol, file);
        return file;
    }

    public CactusFile AddFileFromID(FileSymbol fileSymbol) {
        //Read in file from disk

        string absolutePath;
        if (fileSymbol.ForeignRoot == null)
            absolutePath = Path.GetDirectoryName(RootFilePath) + PathFromID(fileSymbol);
        else
            absolutePath = fileSymbol.ForeignRoot + PathFromID(fileSymbol);

        SourceFile srcFile = new SourceFile(absolutePath);
        CactusFile file = CactusFile.CreateAndAddFile(this, srcFile);
        return file;
    }

    public List<CactusStruct> GetAllStructs() {
        List<CactusStruct> structs = [];
        foreach (var file in _files.Values) {
            structs.AddRange(file.StructStore.GetAll());
        }
        return structs;
    }


    public CactusFile? GetFile(FileSymbol fileSymbol) {
        if (_files.TryGetValue(fileSymbol, out var file))
            return file;
        return null;
    }

    public CactusFile[] GetFiles() => [.. _files.Values];

    static string DefaultOutputName(string inputFile) {
        string srcDir = Path.GetDirectoryName(inputFile)!;

        var os = Environment.OSVersion.Platform;
        string fileExtention = ".out";

        if (os == PlatformID.Win32NT) {
            fileExtention = ".exe";
        }
        else if (os == PlatformID.Unix) {
            fileExtention = ".out";
        }

        return $"{srcDir}/{Path.GetFileNameWithoutExtension(inputFile)}{fileExtention}";
    }

    public string PathFromID(FileSymbol fileSymbol) {
        return string.Join("/", fileSymbol.Folders) + "/" + fileSymbol.Filename + fileSymbol.Extension;
    }

    public CactusMethod GetEntryPoint() => RootFile.Methods.GetExactFunction(_entryPointSymbol)!;


    public bool HasErrors() => _files.Any(p => p.Value.HasErrors());

    public void PrintErrors() {
        foreach (var file in _files.Values)
            file.ErrorHandler.PrintErrors();
    }
}