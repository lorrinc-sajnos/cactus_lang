using System.Runtime.InteropServices.JavaScript;
using CactusLang.Compiling.Codefiles;
using CactusLang.Model;
using CactusLang.Model.Symbols;
using CactusLang.Semantics.Errors;

namespace CactusLang.Semantics;

public class SemanticAnalyzer(CactusGrove grove) {
	public CactusGrove Grove { get; } = grove;
	//public bool HasErrors { get; private set; } = false;

	private Dictionary<FileSymbol, SemanticFileAnalyzer> _analyzers = new();

	public bool AnalyzeGrove() {
		//Start at root
		bool rootResult = AnalyzeFile(Grove.RootFile);
		
		bool hasErrors = !rootResult;
		
		foreach (var analyzer in _analyzers.Values) {
			var fileErrors = analyzer.ErrorHandler.GetErrors();
			if (fileErrors.Count > 0) {
				hasErrors = true;
			}
		}
		return hasErrors;
	}

	bool AnalyzeFile(CactusFile file) {
		var fileAnalyzer = new SemanticFileAnalyzer(this, file);
		
		_analyzers.Add(file.Symbol, fileAnalyzer);
		
		fileAnalyzer.AnalyzeFile();
		try {
		}
		catch (Exception e) {
			return false;
		}
		return true;
	}
	
	/// <summary>
	/// Handles the request for a file. If not yet read, reads it from the disk, then analyzes it.
	/// If file doesn't exist, returns null
	/// </summary>
	/// <param name="fileSymbol"></param>
	/// <returns></returns>
	public CactusFile? RequestFile(FileSymbol fileSymbol) {
		CactusFile? file = Grove.GetFile(fileSymbol);

		//If file is already read, just return
		if (file != null)
			return file;
		//Read new file:
		file = Grove.AddFileFromID(fileSymbol);
		
		AnalyzeFile(file);

		return file;
	}
}