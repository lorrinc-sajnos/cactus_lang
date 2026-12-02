using System.Data.SqlTypes;
using CactusLang.Model.CodeStructure;
using CactusLang.Model.CodeStructure.Entities;
using CactusLang.Model.Holders;
using CactusLang.Util;

namespace CactusLang.Model.Stores;

public class Store<T> where T : class, IHaveName {
    private readonly OrderedDictionary<string, T> _fields = new();

    public T? Get(string name) => _fields.GetValueOrDefault(name);

    public bool Add(T field) => _fields.TryAdd(field.Name, field);

    public List<T> GetAll() => _fields.Values.ToList();
}