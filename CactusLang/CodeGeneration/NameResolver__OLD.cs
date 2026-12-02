using CactusLang.Model;
using CactusLang.Model.CodeStructure;
using CactusLang.Model.CodeStructure.Expressions.PrimaryExpressions;
using CactusLang.Model.CodeStructure.Entities;
using CactusLang.Model.CodeStructure.Entities.Structs;
using CactusLang.Model.CodeStructure.Statements;
using CactusLang.Model.Operators.ObjectReferences;
using CactusLang.Model.Symbols;
using CactusLang.Model.Types;
using CactusLang.Model.Types.EntityTypes;
using CactusLang.Model.Types.PrimitiveTypes;
using CactusLang.Util;
using Entities_CactusMethod = CactusLang.Model.CodeStructure.Entities.CactusMethod;
/*
namespace CactusLang.CodeGeneration;

public class NameResolver__OLD {
    CactusGrove _cactusGrove;
    private CactusFile _currFile;
    private string PREFIX { get; }

    public NameResolver__OLD(CactusFile file) {
        _cactusGrove = file.Grove;
        _currFile = file;
        PREFIX = GetFile(_currFile);
    }

    public static string Sanitize(string str) =>
        str.Replace('*', 'X')
            .Replace("#", "_OBJ");

    #region Constants

    public const string PARAM_SEP = ", ";

    #endregion

    public string GetFileID(FileSymbol symbol) => String.Join("_F_", symbol.Folders) + symbol.Filename + "_FF_";
    public string GetFile(CactusFile file) => GetFileID(file.Symbol);


    public string GetFileIdAsHeaderFile(FileSymbol symbol) => symbol.AsRelPath() + ".h";
    public string GetFileAsHeaderFile(CactusFile file) => GetFileIdAsHeaderFile(file.Symbol);

    public string GetFileIdAsHeaderGuard(FileSymbol symbol) => symbol.AsRelPath('_').ToUpper() + "_H";
    public string GetFileAsHeaderGuard(CactusFile file) => GetFileIdAsHeaderGuard(file.Symbol);


    public static string GetFunctionPostfix(CactusMethod func) {
        var parameters = func.Symbol.GetParameters();
        if (parameters.Count <= 0) return "";

        return "_" + String.Join("_", parameters.Select(p => Sanitize(p.Type.Name)));
    }

    public string GetFileFunc(Entities_CactusMethod func) =>
        GetFile(func.CactusFile) + Sanitize(func.Name) + GetFunctionPostfix(func);

    public string GetFileField(CactusField variable) => GetFile(variable.CactusFile) + variable.Name;

    public string GetFileRefFunc(IncludedFileRef fileRef, Entities_CactusMethod func) =>
        $"{GetFile(fileRef.IncFile.CactusFile)}{GetFunc(func)}";

    public string GetBaseType(CactusType type) {
        switch (type) {
            case EntityType memType:
                return GetEntityName(memType.Entity);
            case PointerType pointerType:
                return $"{GetBaseType(pointerType.PointsTo)}*";
            case PrimitiveType pType:
                return pType.Name;
            default:

                return type.Name;
        }
    }

    #region Struct

    public string GetMemberField(CactusField variable) => GetEntityPrefix(variable.Parent) + variable.Name;
    public string GetStructMethodDcl(Entities_CactusMethod func) {
        return GetBaseType(func.Parent.MemberType) + func.Name + GetFunctionPostfix(func);
    }


    public string GetStructMethodHeader(Entities_CactusMethod func) {
        string header = "";

        header += GetBaseType(func.ReturnType) + " ";
        //In C, no methods, so file function w/ custom name:
        header += GetStructMethodDcl(func);
        //Introduce the "this" pointer as first param
        header += $"({GetBaseType(func.Parent.MemberType)}* this" +
                  GetFuncDclParams_NO_OPEN(func);

        return header;
    }

    public string GetFunctionHeader(Entities_CactusMethod func) {
        string header = "";

        header += GetBaseType(func.ReturnType) + " ";
        header += GetFileFunc(func);
        header += "(" + GetFuncDclParams_NO_OPEN(func);
        return header;
    }

    private string GetFuncDclParams_NO_OPEN(CactusMethod func) {
        string header = "";
        var parameters = func.Symbol.GetParameters();
        if (parameters.Count > 0) {
            //Strunc functions first param is the struct itself
            if (func is CactusMethod)
                header += PARAM_SEP;

            for (int i = 0; i < parameters.Count - 1; i++) {
                var param = parameters[i];
                header += $"{GetBaseType(param.Type)} {param.CName}" + PARAM_SEP;
            }

            header += $"{GetBaseType(parameters[^1].Type)} {parameters[^1].CName}";
        }

        header += ")";
        return header;
    }

    public string GetFuncCallParams_NO_OPEN(CactusMethod func) {
        string header = "";
        var parameters = func.Symbol.GetParameters();
        if (parameters.Count > 0) {
            //Strunc functions first param is the struct itself
            if (func is CactusMethod)
                header += PARAM_SEP;

            for (int i = 0; i < parameters.Count - 1; i++) {
                var param = parameters[i];
                header += $"{param.CName}" + PARAM_SEP;
            }

            header += $"{parameters[^1].CName}";
        }

        header += ")";
        return header;
    }

    #endregion

    #region Methods

    public string GetFunc(CactusMethod mFunc) {
        return mFunc switch {
            Entities_CactusMethod fileFunc => GetFileFunc(fileFunc),
            CactusMethod memFunc => GetMethod(memFunc),
            _ => mFunc.Name
        };
    }

    public string GetMethod(Model.CodeStructure.Entities.CactusMethod mFunc) =>
        GetPrefix(mFunc.Parent) + Sanitize(mFunc.Name) + GetFunctionPostfix(mFunc);

    public string GetEntityName(IEntity entity) => GetFileID(entity.ParentSymbol) + GetPrefix(entity);

    public string GetPrefix(IEntity entity) {
        switch (entity) {
            case CactusFile file:
                return GetFile(file);
            default:
                return GetEntityPrefix(entity);
        }
    }

    private string GetEntityPrefix(IEntity holder) => $"M{holder.Name}_";

    #endregion

    public string GetLocalVar(VariableReference structFieldRef) => structFieldRef.VarName;

    public string GetField(CactusField variableRefVariable) => variableRefVariable.Name;
}*/