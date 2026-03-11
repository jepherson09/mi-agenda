using System.Text.Json;
using backend.Models;

namespace backend.Services;

public class ContactoService
{
    private readonly string _filePath = "contactos.json";

    private List<Contacto> Leer()
    {
        if (!File.Exists(_filePath)) return new List<Contacto>();
        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<Contacto>>(json) ?? new();
    }

    private void Guardar(List<Contacto> lista)
    {
        var json = JsonSerializer.Serialize(lista, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, json);
    }

    public List<Contacto> ObtenerTodos() => Leer();

    public Contacto? ObtenerPorId(Guid id) => Leer().FirstOrDefault(c => c.Id == id);

    public Contacto Crear(Contacto contacto)
    {
        var lista = Leer();
        contacto.Id = Guid.NewGuid();
        lista.Add(contacto);
        Guardar(lista);
        return contacto;
    }

    public bool Actualizar(Guid id, Contacto actualizado)
    {
        var lista = Leer();
        var index = lista.FindIndex(c => c.Id == id);
        if (index == -1) return false;
        actualizado.Id = id;
        lista[index] = actualizado;
        Guardar(lista);
        return true;
    }

    public bool Eliminar(Guid id)
    {
        var lista = Leer();
        var contacto = lista.FirstOrDefault(c => c.Id == id);
        if (contacto == null) return false;
        lista.Remove(contacto);
        Guardar(lista);
        return true;
    }
}