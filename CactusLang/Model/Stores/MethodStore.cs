using CactusLang.Model.CodeStructure;
using CactusLang.Model.CodeStructure.Entities;
using CactusLang.Model.Holders;
using CactusLang.Model.Symbols;

namespace CactusLang.Model.Stores;

public class MethodStore {
    private readonly OrderedDictionary<MethodSymbol, CactusMethod> _functions = new();

    public CactusMethod? GetExactFunction(MethodSymbol id) {
        if (!_functions.ContainsKey(id)) {
            //throw new Exception($"Function {id} does not exist.");

            //:(
            foreach (var manualSearch in _functions.Values)
                if (manualSearch.Symbol.Equals(id))
                    return manualSearch;

            return null;
        }

        return _functions[id];
    }

    public bool ContainsExactFunction(FuncCandidate id) =>
        _functions.Keys.Any(f => f.ExactSignatureMatch(id));

    public CactusMethod? GetExactFunction(FuncCandidate sign) {
        var matches = _functions.Keys.Where(f => f.ExactSignatureMatch(sign)
        );
        var functionSymbols = matches as MethodSymbol[] ?? matches.ToArray();
        if (functionSymbols.Count() != 1) return null;
        return _functions[functionSymbols.First()];
    }


    public CactusMethod? GetMatchingFunction(FuncCandidate id) {
        MethodSymbol? guessedId = GetMatchingId(id);

        if (guessedId == null)
            return null;

        return _functions[guessedId];
    }

    public bool ContainsMatchingFunction(FuncCandidate id) {
        if (ContainsExactFunction(id)) return true;

        MethodSymbol? guessedId = GetMatchingId(id);
        return guessedId != null;
    }

    public MethodSymbol? GetMatchingId(FuncCandidate signature) {
        //Check for ones with same name and parameter count
        var matchingFunctions =
            _functions.Keys
                .Where(f => f.Name.Equals(signature.Name) && f.Params.Count == signature.Params.Count)
                .ToList();

        if (matchingFunctions.Count == 0)
            return null;

        foreach (var possibleFunc in matchingFunctions) {
            if (possibleFunc.DoesMatchCandidate(signature))
                return possibleFunc;
        }


        return null;
    }

    public bool AddFunction(CactusMethod variable) {
        if (_functions.ContainsKey(variable.Symbol)) {
            //throw new Exception($"Function {variable.Name} already exists");
            return false;
        }

        //If has functions, check for correct overload
        //if(_fileFunctions.Count>0) {
        var overloads = _functions.Values
            .Where(f => f.Name.Equals(variable.Name));

        if (overloads.Any() && overloads.First().ReturnType != variable.ReturnType)
            //Error!
            return false;


        _functions.Add(variable.Symbol, variable);
        return true;
    }

    public List<CactusMethod> GetMethod() => _functions.Values.ToList();
}