using CactusLang.Model;
using CactusLang.Model.CodeStructure;
using CactusLang.Model.CodeStructure.Expressions.PrimaryExpressions;
using CactusLang.Model.CodeStructure.Entities;
using CactusLang.Model.CodeStructure.Entities.IncludedFiles;
using CactusLang.Model.CodeStructure.Entities.Structs;
using CactusLang.Model.CodeStructure.Statements;
using CactusLang.Model.Operators.ObjectReferences;
using CactusLang.Model.Symbols;
using CactusLang.Model.Types;
using CactusLang.Model.Types.EntityTypes;
using CactusLang.Model.Types.PrimitiveTypes;
using CactusLang.Util;
using Entities_CactusMethod = CactusLang.Model.CodeStructure.Entities.CactusMethod;

namespace CactusLang.CodeGeneration;

public class NameResolver(CactusFile file) {
    private CactusGrove _cactusGrove = file.Grove;
    private CactusFile _currFile = file;

    #region Constants

    const string PATH_SEP = "_F_";
    const string FILE_SEP = "_FF_";
    public const string PARAM_SEP = ",";
    const string PARAM_HEADER_SEP = "_";
    const string ENTITY_SEP = "_M_";

    #endregion

    public string GetVar(VariableSymbol variable) => variable.Name;

    public string GetVarRef(VarRefExpression structFieldRef) => structFieldRef.VarName;
    public string GetVarDcl(VariableSymbol variable) => GetType(variable.Type) + " " + variable.Name;

    public static string SanitizeTypesafe(string str) =>
        str.Replace('*', 'X')
            .Replace("#", "_OBJ");


    public string GetFileAsHeaderFile(FileSymbol symbol) => symbol.AsRelPath() + ".h";
    public string GetFileAsHeaderGuard(FileSymbol symbol) => GetFileSymbol(symbol).ToUpper() + "_H";

    public string GetFileSymbol(FileSymbol symbol) =>
        String.Join(PATH_SEP, symbol.Folders) + symbol.Filename + FILE_SEP;

    //TODO object
    public string GetType(CactusType type) => type.Name;


    public string GetEntityName(IEntity entity) {
        var parent =
            entity.Parent is not null
                ? GetEntityName(entity.Parent) + ENTITY_SEP
                : "";

        var name = entity switch {
            IncludedFile includedFile => GetEntityName(includedFile.CactusFile),
            CactusFile cactusFile => GetFileSymbol(cactusFile.Symbol),
            _ => SanitizeTypesafe(entity.Name)
        };

        return parent + name;
    }

    public string GetFieldName(CactusField field) => field.Name;


    public string GetMethodName(MethodSymbol method) {
        var owner = GetEntityName(method.Parent);
        var name = SanitizeTypesafe(method.Name);

        var parameters = method.Params.Values.Select(x => SanitizeTypesafe(GetType(x.Type))).ToList();
        var parameterJoined = string.Join(PARAM_HEADER_SEP, parameters);
        var returnType = method.ReturnType.Equals(PrimitiveType.VOID)
            ? ""
            : "_RTN_" + SanitizeTypesafe(method.ReturnType.Name);

        return $"{owner}_{name}_{parameterJoined}{returnType}";
    }

    public string GetMethodHeader(MethodSymbol method, params List<VariableSymbol> extraParams) {
        string header = "";

        header += GetType(method.ReturnType) + " ";
        header += GetMethodName(method);
        var parameters = new List<VariableSymbol>(extraParams);
        parameters.AddRange(method.GetParameters());

        //Parameters
        header += "(";
        header += string.Join(PARAM_SEP+" ", parameters.Select(GetVarDcl));
        header += ")";
        return header;
    }

    public string GetStructMethodHeader(MethodSymbol structMethod) {
        VariableSymbol thisPtr = new VariableSymbol(structMethod.Parent.MemberType.GetPointer(), "this");
        return GetMethodHeader(structMethod, thisPtr);
    }
}