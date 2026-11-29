using CactusLang.CodeGeneration.CCodeGenerator;
using CactusLang.Model;

namespace CactusLang.CodeGeneration;

public class GroveGenerator {
    public GroveGenerator(CactusGrove grove) {
        Grove = grove;

        string headerPath = $"{Grove.RootFolder}/src/type_table.h";
        TypeTable_H = new CFile(headerPath);
        StructTable = new StructTable();
    }

    private CactusGrove Grove { get; }
    private StructTable StructTable { get; }

    public void GenerateSourceFiles() {
        GenerateIDs();
        
        GenerateCactusFiles();
        //GenerateTypeTableFile();
    }

    private void GenerateIDs() {
        foreach (var cactusStruct in Grove.GetAllStructs()) {
            StructTable.AddStruct(cactusStruct);
        }
        
    }

    private void GenerateCactusFiles() {
        var mainCodeGenerator = new FileGenerator(this, Grove.RootFile, Grove.RootFile.SourceFile.Path, StructTable);

        mainCodeGenerator.GenerateEntryFileCode();
        mainCodeGenerator.GenerateFiles();

        var otherFiles = Grove.GetFiles().ToList();
        otherFiles.Remove(Grove.RootFile);
        foreach (var file in otherFiles) {
            var codeGenerator = new FileGenerator(this, file, file.SourceFile.Path, StructTable);

            codeGenerator.GenerateCode();
            codeGenerator.GenerateFiles();
        }
    }

    public CFile TypeTable_H { get; }

    private void GenerateTypeTableFile() {
        TypeTable_H.AddAsMultipleLines(
            CodeScope.Location.TOP,
            """"
            #ifndef __CCTS_TYPE_TABLE_H
            #define __CCTS_TYPE_TABLE_H
            """"
        );
        
        var structs = Grove.GetAllStructs();
        
        CodeScope structIDs = new CodeScope(); 
        
        //Collect structs
        foreach (var structDef in structs) {
        }


        TypeTable_H.AddLineBot("#endif");

        TypeTable_H.WriteToFile();
    }

    public List<CFile> CFilesGenerated { get; } = [];
    public List<CFile> HFilesGenerated { get; } = [];
}