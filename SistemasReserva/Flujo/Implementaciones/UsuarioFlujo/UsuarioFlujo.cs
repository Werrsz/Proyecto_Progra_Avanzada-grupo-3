using Abstracciones.DTOs.Usuario;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IRolDA;
using Abstracciones.Interfaces.DA.IUsuarioDA;
using Abstracciones.Interfaces.Flujo.IUsuarioFlujo;
using Abstracciones.Interfaces.Servicios;
using Abstracciones.Modelos;
using Flujo.Mapeos;

namespace Flujo.Implementaciones.UsuarioFlujo;

public class UsuarioFlujo(IUsuarioDa usuarioDa, IRolDa rolDa, IHasherContrasena hasher) : IUsuarioFlujo
{
    public async Task<List<UsuarioRespuestaDto>> ListarTodos() =>
        (await usuarioDa.ListarTodos()).Select(u => u.ADto()).ToList();

    public async Task<UsuarioRespuestaDto> ObtenerUsuario(int idUsuario) =>
        (await usuarioDa.ObtenerUsuario(idUsuario) ?? throw NoEncontrado(idUsuario)).ADto();

    public async Task<UsuarioRespuestaDto> CrearUsuario(UsuarioCrearDto dto)
    {
        var correo = NormalizarCorreo(dto.Correo);
        await ValidarDatos(correo, dto.Identificacion.Trim(), dto.IdRol, excluirIdUsuario: null);

        var creado = await usuarioDa.CrearUsuario(new Usuario
        {
            Nombre = dto.Nombre.Trim(),
            Identificacion = dto.Identificacion.Trim(),
            Correo = correo,
            PasswordHash = hasher.Hashear(dto.Contrasena),
            IdRol = dto.IdRol,
            Activo = true
        });

        return await ObtenerUsuario(creado.IdUsuario);
    }

    public async Task<UsuarioRespuestaDto> ModificarUsuario(int idUsuario, UsuarioActualizarDto dto)
    {
        var correo = NormalizarCorreo(dto.Correo);
        await ValidarDatos(correo, dto.Identificacion.Trim(), dto.IdRol, excluirIdUsuario: idUsuario);

        var datos = new Usuario
        {
            Nombre = dto.Nombre.Trim(),
            Identificacion = dto.Identificacion.Trim(),
            Correo = correo,
            // Vacío = conservar la contraseña actual (ver IUsuarioDa.ModificarUsuario).
            PasswordHash = string.IsNullOrWhiteSpace(dto.Contrasena) ? string.Empty : hasher.Hashear(dto.Contrasena),
            IdRol = dto.IdRol,
            Activo = dto.Activo
        };

        _ = await usuarioDa.ModificarUsuario(idUsuario, datos) ?? throw NoEncontrado(idUsuario);
        return await ObtenerUsuario(idUsuario);
    }

    public async Task EliminarUsuario(int idUsuario)
    {
        if (!await usuarioDa.EliminarUsuario(idUsuario)) throw NoEncontrado(idUsuario);
    }

    private async Task ValidarDatos(string correo, string identificacion, int idRol, int? excluirIdUsuario)
    {
        if (await rolDa.ObtenerRol(idRol) is null)
            throw new NoEncontradoException($"No existe el rol {idRol}.");
        if (await usuarioDa.ExisteCorreo(correo, excluirIdUsuario))
            throw new ConflictoException($"Ya existe un usuario con el correo '{correo}'.");
        if (await usuarioDa.ExisteIdentificacion(identificacion, excluirIdUsuario))
            throw new ConflictoException($"Ya existe un usuario con la identificación '{identificacion}'.");
    }

    private static string NormalizarCorreo(string correo) => correo.Trim().ToLowerInvariant();

    private static NoEncontradoException NoEncontrado(int idUsuario) => new($"No existe el usuario {idUsuario}.");
}
