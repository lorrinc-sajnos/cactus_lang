using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Runtime.InteropServices.JavaScript;
using CactusLang.Model.CodeStructure;
using CactusLang.Model.CodeStructure.Entities;
using CactusLang.Model.CodeStructure.Entities.Structs;
using CactusLang.Model.Symbols;

namespace CactusLang.Model;

/// <summary>
/// Holds all the structs the grove uses, used for generating the variable and methodtables.
/// </summary>
public class StructTable {
    private readonly Random _generator = new();

    private ulong GetUint64(Random rand) {
        uint firstHalf = (uint)rand.NextInt64();
        uint secondHalf = (uint)rand.NextInt64();
        //Bit stuff
        return ((ulong)firstHalf<<32) | secondHalf;
    }
    
    
    private ulong GetNewID(HashSet<ulong> set) {
        ulong newID = GetUint64(_generator);
        while (set.Contains(newID)) {
            newID = GetUint64(_generator);
        }
        set.Add(newID);
        return newID;
    }
    
    private HashSet<ulong> _structIds = new();
    private OrderedDictionary<StructID, Metadata> _structs = new();
    public void AddStruct(CactusStruct cctsStruct) { 
        ulong structNumID = GetNewID(_structIds);
        var metadata = new Metadata(structNumID);
        _structs.Add(cctsStruct.ID, metadata );

        foreach (var method in cctsStruct.GetMethods()) 
            AddMethod(method);

        foreach (var field in cctsStruct.GetFields()) 
            AddField(field);
    }



    private readonly HashSet<ulong> _methodIds = new();
    private readonly OrderedDictionary<FunctionSignature, Metadata> _methods = new();
    private void AddMethod(CactusMethod method) {
        var id = GetNewID(_methodIds);
        _methods.Add(method.GetSignature, new Metadata(id));
    }
    
    private HashSet<ulong> _fieldIds = new();
    private OrderedDictionary<VariableSymbol, FieldMetadata> _fields = new();
    private void AddField(CactusField f) {
        ulong id =  GetNewID(_fieldIds);
        
        
        var meta = new FieldMetadata(id, 0);
        
    }
}


public readonly struct Metadata(ulong numericId ) {
    public ulong NumericId { get; } = numericId;
}
public readonly struct FieldMetadata(ulong numericId, ulong offset) {
    public ulong NumericId { get; } = numericId;
    public ulong Offset { get; } = offset;
}