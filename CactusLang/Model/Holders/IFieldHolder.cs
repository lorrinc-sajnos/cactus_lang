using CactusLang.Model.CodeStructure;
using CactusLang.Model.CodeStructure.Entities;

namespace CactusLang.Model.Holders;

public interface IFieldHolder<TField> where TField : CactusField {
    public TField? GetField(string name);

    public List<TField> GetFields();
}