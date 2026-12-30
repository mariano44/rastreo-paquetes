import { api, type Sucursal, type Usuario } from '../api'
import { Aviso, Campo, Formulario, useCarga } from '../comunes'

export function Administracion() {
  const usuarios = useCarga<Usuario[]>('usuarios')
  const sucursales = useCarga<Sucursal[]>('sucursales')

  return (
    <>
      <h1>Administración</h1>
      <Aviso>{usuarios.error || sucursales.error}</Aviso>
      <h2>Usuarios</h2>
      <div className="detalle">
        <div className="tabla">
          <table>
            <thead><tr><th>Nombre</th><th>Correo</th><th>Rol</th></tr></thead>
            <tbody>{usuarios.datos?.map((u) => <tr key={u.id}><td>{u.nombre}</td><td>{u.correo}</td><td>{u.rol}</td></tr>)}</tbody>
          </table>
        </div>
        <section className="tarjeta">
          <h3>Agregar usuario</h3>
          <Formulario boton="Agregar usuario" alEnviar={async (c) => { await api('usuarios', c); usuarios.recargar() }}>
            <Campo etiqueta="Nombre"><input name="nombre" required maxLength={120} /></Campo>
            <Campo etiqueta="Correo"><input name="correo" type="email" required maxLength={200} autoComplete="off" /></Campo>
            <Campo etiqueta="Contraseña (mínimo 10 caracteres)"><input name="contrasena" type="password" required minLength={10} maxLength={100} autoComplete="new-password" /></Campo>
            <Campo etiqueta="Rol"><select name="rol"><option>Operador</option><option>Administrador</option></select></Campo>
          </Formulario>
        </section>
      </div>
      <h2>Sucursales</h2>
      <div className="detalle">
        <div className="tabla">
          <table>
            <thead><tr><th>Nombre</th><th>Ciudad</th></tr></thead>
            <tbody>{sucursales.datos?.map((s) => <tr key={s.id}><td>{s.nombre}</td><td>{s.ciudad}</td></tr>)}</tbody>
          </table>
        </div>
        <section className="tarjeta">
          <h3>Agregar sucursal</h3>
          <Formulario boton="Agregar sucursal" alEnviar={async (c) => { await api('sucursales', c); sucursales.recargar() }}>
            <Campo etiqueta="Nombre"><input name="nombre" required maxLength={120} /></Campo>
            <Campo etiqueta="Ciudad"><input name="ciudad" required maxLength={120} /></Campo>
          </Formulario>
        </section>
      </div>
    </>
  )
}
