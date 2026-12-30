import { Link, useSearchParams } from 'react-router'
import type { EnvioResumen, Pagina } from '../api'
import { Aviso, EstadoEtiqueta, fechaCorta, NOMBRE_ESTADO, useCarga } from '../comunes'

export function Envios() {
  // Los filtros viven en la URL: se conservan al volver atrás o compartir el enlace.
  const [filtros, setFiltros] = useSearchParams()
  const pagina = Number(filtros.get('pagina') ?? 1)
  const { datos, error } = useCarga<Pagina<EnvioResumen>>(`envios?${filtros}`)

  function cambiar(clave: string, valor: string) {
    setFiltros((previos) => {
      const nuevos = new URLSearchParams(previos)
      if (clave !== 'pagina') nuevos.delete('pagina')
      if (valor) nuevos.set(clave, valor)
      else nuevos.delete(clave)
      return nuevos
    }, { replace: clave === 'buscar' })
  }

  const paginas = datos ? Math.max(1, Math.ceil(datos.total / datos.tamano)) : 1

  return (
    <>
      <div className="encabezado">
        <h1>Envíos</h1>
        <Link to="/envios/nuevo" className="boton">Registrar envío</Link>
      </div>
      <div className="filtros">
        <input type="search" placeholder="Guía, cliente o destinatario" aria-label="Buscar envíos"
          value={filtros.get('buscar') ?? ''} onChange={(e) => cambiar('buscar', e.target.value)} />
        <select aria-label="Estado" value={filtros.get('estado') ?? ''} onChange={(e) => cambiar('estado', e.target.value)}>
          <option value="">Todos los estados</option>
          {Object.entries(NOMBRE_ESTADO).map(([valor, nombre]) => <option key={valor} value={valor}>{nombre}</option>)}
        </select>
      </div>
      <Aviso>{error}</Aviso>
      {!datos ? !error && <p className="tenue">Cargando…</p> : datos.total === 0 ? (
        <p className="tenue">No hay envíos con esos filtros.</p>
      ) : (
        <>
          <div className="tabla">
            <table>
              <thead><tr><th>Guía</th><th>Cliente</th><th>Destinatario</th><th>Ruta</th><th>Estado</th><th>Entrega estimada</th></tr></thead>
              <tbody>
                {datos.elementos.map((e) => (
                  <tr key={e.id}>
                    <td><Link to={`/envios/${e.id}`} className="guia">{e.numeroGuia}</Link></td>
                    <td>{e.cliente}</td>
                    <td>{e.destinatarioNombre}</td>
                    <td>{e.origen} → {e.destino}</td>
                    <td><EstadoEtiqueta estado={e.estado} /></td>
                    <td>{fechaCorta(e.fechaEntregaEstimada)}{e.atrasado && <strong className="atraso"> Atrasado</strong>}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
          <div className="paginacion">
            <span className="tenue">{datos.total} envíos, página {pagina} de {paginas}</span>
            <button className="secundario" disabled={pagina <= 1} onClick={() => cambiar('pagina', String(pagina - 1))}>Anterior</button>
            <button className="secundario" disabled={pagina >= paginas} onClick={() => cambiar('pagina', String(pagina + 1))}>Siguiente</button>
          </div>
        </>
      )}
    </>
  )
}
