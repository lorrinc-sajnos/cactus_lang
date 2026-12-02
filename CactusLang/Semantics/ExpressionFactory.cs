using System.Numerics;
using Antlr4.Runtime;
using CactusLang.Model;
using CactusLang.Model.CodeStructure;
using CactusLang.Model.CodeStructure.Expressions;
using CactusLang.Model.CodeStructure.Expressions.PrimaryExpressions;
using CactusLang.Model.CodeStructure.Expressions.PrimaryExpressions.LiteralExpressions;
using CactusLang.Model.CodeStructure.Expressions.PrimaryExpressions.ObjectReference;
using CactusLang.Model.CodeStructure.Entities;
using CactusLang.Model.Errors;
using CactusLang.Model.Operators;
using CactusLang.Model.Operators.ObjectReferences;
using CactusLang.Model.Operators.Unary;
using CactusLang.Model.Scopes;
using CactusLang.Model.Symbols;
using CactusLang.Model.Types;
using CactusLang.Model.Types.EntityTypes;
using CactusLang.Model.Types.Literals;
using CactusLang.Model.Types.PrimitiveTypes;
using CactusLang.Semantics.Errors;
using CactusLang.Util;
using FieldReference = CactusLang.Model.CodeStructure.Expressions.PrimaryExpressions.FieldReference;
using GP = GrammarParser;
using IncludedFileRef = CactusLang.Model.CodeStructure.Expressions.PrimaryExpressions.IncludedFileRef;

namespace CactusLang.Semantics;

//*
public class ExpressionFactory {
    private readonly CactusFile _file;
    private readonly ErrorHandler _errorHandler;
    private readonly Scope _scope;
    private readonly GrammarParser.ExpressionContext _startExpression;


    public ExpressionFactory(CactusFile cactusFile, SemanticFileAnalyzer analyzer, Scope scope,
        GP.ExpressionContext expNode) {
        _errorHandler = analyzer.ErrorHandler;
        _scope = scope;
        _file = cactusFile;
        _startExpression = expNode;
    }

    public Expression EvaluateExpression() {
        var result = EvaluateExpressionCtx(_startExpression);

        return result;
    }

    private Expression EvaluateExpressionCtx(GP.ExpressionContext ctx) {
        //Primary Expression
        if (ctx.primaryExp() != null) {
            return GetPrimaryExp(ctx.primaryExp());
        }

        //If not, then evaluate left and right expression
        if (ctx.expression() == null)
            throw new ImpossibleException();

        var operands = ctx.expression();

        var leftVar = operands[0];
        var rightVar = operands[1];

        var leftExp = EvaluateExpressionCtx(leftVar);
        var rightExp = EvaluateExpressionCtx(rightVar);

        string operatorStr = "";

        //Get operator
        operatorStr = GetOperator(ctx);

        var nodeOperator = Operator.GetById(operatorStr);

        //Handle assignment differently
        if (nodeOperator.Level == Operator.OperatorLvl.Assignment)
            return HandleAssignment(ctx, leftExp, nodeOperator, rightExp);

        return new OperationExpression(leftExp, nodeOperator, rightExp);
    }

    private Expression HandleAssignment(GP.ExpressionContext ctx, Expression leftExp, Operator nodeOperator,
        Expression rightExp) {
        CactusType leftType = leftExp.GetResultType(), rightType = rightExp.GetResultType();
        
        if (!leftType.AcceptVarOfThisType(rightType)) {
            return _errorHandler.ErrorInExpression(
                CactusError.TYPE_MISMATCH, ctx, rightType,
                leftType
            );
        }
        
        if (!leftExp.IsLValue())
            return _errorHandler.ErrorInExpression(CactusError.RVALUE_ASG, ctx, ctx.expression()[0].GetText());

        return new OperationExpression(leftExp, nodeOperator, rightExp);
    }

    #region Primary Expression

    private Expression GetPrimaryExp(GP.PrimaryExpContext ctx) {
        if (ctx.primaryExpVal() != null) {
            var valType = GetPrimaryExpVal(ctx.primaryExpVal());
            if (valType is not PrimaryExpression primExp)
                return valType;

            if (ctx.opLeftUn() != null) {
                UnaryOp op = UnaryOp.GetLeftById(ctx.opLeftUn().GetText());
                return new UnOpPrimaryExpression(primExp, op);
            }

            if (ctx.opRightUn() != null) {
                UnaryOp op = UnaryOp.GetRightById(ctx.opRightUn().GetText());
                return new UnOpPrimaryExpression(primExp, op);
            }

            return valType;
        }

        if (ctx.methodCall() != null) {
            return GetPrimaryExp_ObjFuncCall(ctx);
        }

        if (ctx.fieldRef() != null) {
            return GetPrimaryExp_FieldRef(ctx);
        }

        if (ctx.alloc() != null) {
            return GetPrimaryExp_GetAlloc(ctx.alloc());
        }

        return new Expression.Error();
    }

    private Expression GetPrimaryExp_ObjFuncCall(GP.PrimaryExpContext ctx) {
        var expression = GetPrimaryExp(ctx.primaryExp());
        if (expression is not PrimaryExpression primaryExpr)
            return new Expression.Error();

        var funcCallCtx = ctx.methodCall();
        AccessType refOp = GetRefOp(funcCallCtx.accOp());

        IEntity? refObj = GetRefObj(expression.GetResultType(), refOp);
        if (refObj == null)
            return _errorHandler.ErrorInExpression(CactusError.BAD_OBJ_REF, ctx, ctx.GetText());

        var funcParams = GetFuncParams(funcCallCtx.funcCall());
        var instFuncCand = GetFuncCandidate(funcCallCtx.funcCall().funcRef().GetText(), funcParams);

        var structFunc = refObj.GetMatchingMethod(instFuncCand);

        if (structFunc == null) {
            return _errorHandler.ErrorInExpression(CactusError.ID_NOT_FOUND, funcCallCtx.funcCall(),
                funcCallCtx.funcCall().GetText());
        }


        return new MethodCallExp(primaryExpr, funcParams, new MethodCall(refObj, structFunc, refOp));
    }

    //TODO 
    //namármost ez Pointer legyen, vagy variable?
    private Expression GetPrimaryExp_FieldRef(GP.PrimaryExpContext ctx) {
        var expression = GetPrimaryExp(ctx.primaryExp());
        if (expression is not PrimaryExpression primaryExpr)
            return new Expression.Error();

        var fieldRefCtx = ctx.fieldRef();
        var refOp = GetRefOp(fieldRefCtx.accOp());

        IEntity? refObj = GetRefObj(expression.GetResultType(), refOp);
        if (refObj == null)
            return _errorHandler.ErrorInExpression(CactusError.BAD_OBJ_REF, ctx, ctx.GetText());


        string fieldName = fieldRefCtx.varRef().GetText();
        CactusField? field = refObj.GetField(fieldName);

        if (field == null) {
            return _errorHandler.ErrorInExpression(CactusError.ID_NOT_FOUND, fieldRefCtx.varRef(), fieldName);
        }

        return new ObjectFieldRefExp(primaryExpr, new Model.Operators.ObjectReferences.FieldReference(refObj, field, refOp));
    }

    private Expression GetPrimaryExp_GetAlloc(GP.AllocContext ctx) {
        CactusType type = _scope.GetType(ctx.type());
        return new Alloc(type);
    }

    #region PrimaryExpVal

    private Expression GetPrimaryExpVal(GP.PrimaryExpValContext ctx) {
        if (ctx.parenthsExp() != null)
            return GetParnenthsExp(ctx.parenthsExp());

        if (ctx.funcCall() != null)
            return GetFuncCall(ctx.funcCall());

        if (ctx.varRef() != null)
            return GetVarRef(ctx.varRef());

        if (ctx.literalExp() != null)
            return GetLiteralExp(ctx.literalExp());

        //TODO 
        //ppc funcCall

        return new Expression.Error();
    }

    private Expression GetParnenthsExp(GP.ParenthsExpContext ctx) {
        return new ParenthsExp(EvaluateExpressionCtx(ctx.expression()));
    }

    private Expression GetFuncCall(GP.FuncCallContext ctx) {
        var paramEpxs = GetFuncParams(ctx);
        FuncCandidate funcCand = GetFuncCandidate(ctx.funcRef().GetText(), paramEpxs);

        CactusMethod? func = _scope.GetMatchingFunction(funcCand);
        if (func == null) {
            return _errorHandler.ErrorInExpression(CactusError.ID_NOT_FOUND, ctx, funcCand.ToString());
        }

        return new FuncCallExp(func, paramEpxs);
    }

    //TODO eldönteni: ez most pointer legyen van sima
    private Expression GetVarRef(GP.VarRefContext varRef) {
        string id = varRef.GetText();
        var symbol = _scope.GetVariable(id);

        if (symbol != null) {
            if (symbol is FieldSymbol fieldSymbol)
                return new FieldReference(fieldSymbol);
            return new  VarRefExpression(symbol);
        }

        //Try file reference
        var incFile = _file.IncludeManager.GetIncludedFile(id);
        if (incFile != null) {
            return new IncludedFileRef(incFile);
        }

        return new Expression.Error();
    }

    private Expression GetLiteralExp(GP.LiteralExpContext literalCtx) {
        string literalTxt = literalCtx.GetText();

        //Get literals
        //TODO null

        if (literalCtx.numLiteral() != null) {
            string? sign = null;
            if (literalCtx.numLiteral().numSign() != null)
                sign = literalCtx.numLiteral().numSign().GetText();

            //Float conversion
            var floatCtx = literalCtx.numLiteral().floatLiteral();
            if (floatCtx != null) {
                var result = FloatParser.Parse(floatCtx.GetText());
                //If parsing is successful
                if (result?.Category is FloatCategory.SINGLE or FloatCategory.DOUBLE)
                    return new FloatLiteralExpr(result);

                return _errorHandler.ErrorInExpression(CactusError.LITERAL_ERROR, literalCtx, literalTxt);
            }

            //Integer
            var intCtx = literalCtx.numLiteral().intLiteral();
            if (intCtx != null) {
                try {
                    BigInteger? value = IntegerParser.Parse(intCtx.GetText());
                    if (value == null)
                        return _errorHandler.ErrorInExpression(
                            CactusError.LITERAL_ERROR, literalCtx, literalTxt);

                    return new IntLiteralExpr(new LiteralIntegerType(value.Value, sign));
                }
                catch (FormatException) {
                    return _errorHandler.ErrorInExpression(CactusError.LITERAL_ERROR, literalCtx, literalTxt);
                }
            }
        }

        if (literalCtx.charLiteral() != null) {
            try {
                string val = literalCtx.charLiteral().GetText();
                return new CharLiteral(IntegerType.CH08, literalCtx.charLiteral().GetText());
            }
            catch (FormatException) {
                return _errorHandler.ErrorInExpression(CactusError.LITERAL_ERROR, literalCtx, literalTxt);
            }
        }

        if (literalCtx.boolLiteral() != null) {
            return new BoolLiteral(literalCtx.boolLiteral().GetText());
        }

        if (literalCtx.strLiteral() != null) {
            return new StringLiteral(literalCtx.strLiteral().GetText());
        }
        //if (literalCtx.varRef() != null) { }

        return new Expression.Error();
    }

    #endregion

    /*private Expression GetAlloc(GP.AllocContext ctx) {
        CactusType allocType;
        if (ctx.type() != null) {
            allocType = _typeSystem.Get(ctx.type());
        }
        else if (ctx.expression() != null) {
            allocType = EvaluateExpression(ctx.expression());
        }
        else {
            return _errorHandler.ErrorInExpression(CactusError.TODO_ERROR.CompTime(ctx));
        }

        return allocType.GetPointer();
    }*/

    #endregion

    #region Util

    private static string GetOperator(GP.ExpressionContext ctx) {
        string operatorStr = "";
        if (ctx.opMultLvl() != null)
            operatorStr = ctx.opMultLvl().GetText();
        else if (ctx.opAddLvl() != null)
            operatorStr = ctx.opAddLvl().GetText();
        else if (ctx.opBitLvl() != null)
            operatorStr = ctx.opBitLvl().GetText();
        else if (ctx.opCompLvl() != null)
            operatorStr = ctx.opCompLvl().GetText();
        else if (ctx.opAssignmentLvl() != null)
            operatorStr = ctx.opAssignmentLvl().GetText();


        return operatorStr;
    }


    private List<Expression> GetFuncParams(GP.FuncCallContext ctx) {
        List<Expression> paramExps = new List<Expression>();

        if (ctx.funcParamVals() != null) {
            foreach (var exp in ctx.funcParamVals().expression()) {
                paramExps.Add(EvaluateExpressionCtx(exp));
            }
        }

        return paramExps;
    }

    private FuncCandidate GetFuncCandidate(string funcName, List<Expression> paramExps, CactusType? returnType = null) {
        List<CactusType> paramTypes = new List<CactusType>();

        foreach (var exp in paramExps) {
            paramTypes.Add(exp.GetResultType());
        }

        return new FuncCandidate(funcName, paramTypes);
    }


    private AccessType GetRefOp(GP.AccOpContext ctx) {
        string txt = ctx.GetText();
        if (txt == ".")
            return AccessType.REFERENCE;
        return AccessType.ACCESS;
    }

    private IEntity? GetRefObj(CactusType objType, AccessType refOp) {
        var from = objType;

        if (refOp == AccessType.REFERENCE) {
            if (objType is not PointerType pointer)
                return null;
            from = pointer.PointsTo;
        }

        if (from is not EntityType type) {
            return null;
        }

        return type.Entity;
    }

    #endregion
} //*/