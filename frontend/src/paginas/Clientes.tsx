import { api, type Cliente } from '../api'
import { Aviso, Campo, Formulario, useCarga } from '../comunes'

export function Clientes() {
  const { datos, error, recargar } = useCarga<Cliente[]>('clientes')

  return (
    <>
      <h1>Clientes</h1>
      <div className="detalle">
        <div>
          <Aviso>{error}</Aviso>
          {datos?.length === 0 && <p className="tenue">Aún no hay clientes. Registra el primero.</p>}
          {!!datos?.length && (
            <div className="tabla">
              <table>
                <thead><tr><th>Nombre</th><th>Teléfono</th><th>Correo</th><th className="numero">Envíos</th></tr></thead>
                <tbody>
                  {datos.map((c) => (
                    <tr key={c.id}><td>{c.nombre}</td><td>{c.telefono}</td><td>{c.correo ?? 'Sin correo'}</td><td className="numero">{c.totalEnvios}</td></tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>
        <section className="tarjeta">
          <h2>Registrar cliente</h2>
          <Formulario boton="Registrar cliente" alEnviar={async (c) => {
            await api('clientes', { ...c, correo: c.correo || null })
            recargar()
          }}>
            <Campo etiqueta="Nombre"><input name="nombre" required maxLength={120} /></Campo>
            <Campo etiqueta="Teléfono"><input name="telefono" type="tel" required maxLength={20} /></Campo>
            <Campo etiqueta="Correo (opcional)"><input name="correo" type="email" maxLength={200} /></Campo>
          </Formulario>
        </section>
      </div>
    </>
  )
}
