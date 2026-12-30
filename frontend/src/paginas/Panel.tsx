import { useState } from 'react'
import { Link } from 'react-router'
import type { EntregaDia, Panel } from '../api'
import { Aviso, EstadoEtiqueta, fechaCorta, useCarga } from '../comunes'

export function PanelPagina() {
  const [dias, setDias] = useState(14)
  const { datos, error } = useCarga<Panel>(`panel?dias=${dias}`)
  if (error) return <Aviso>{error}</Aviso>
  if (!datos) return <p className="tenue">Cargando…</p>

  const entregados = datos.entregasPorDia.reduce((s, d) => s + d.entregados, 0)
  const aTiempo = datos.entregasPorDia.reduce((s, d) => s + d.aTiempo, 0)

  return (
    <>
      <div className="encabezado">
        <h1>Panel</h1>
        <select aria-label="Periodo" value={dias} onChange={(e) => setDias(Number(e.target.value))}>
          <option value={7}>Últimos 7 días</option>
          <option value={14}>Últimos 14 días</option>
          <option value={30}>Últimos 30 días</option>
        </select>
      </div>
      <dl className="cifras">
        <div><dt>Envíos activos</dt><dd>{datos.activos}</dd></div>
        <div><dt>Atrasados</dt><dd>{datos.totalAtrasados}</dd></div>
        <div><dt>Entregados en el periodo</dt><dd>{entregados}</dd></div>
        <div><dt>Entregados a tiempo</dt><dd>{entregados ? `${Math.round((aTiempo / entregados) * 100)}%` : 'Sin datos'}</dd></div>
      </dl>
      <section className="tarjeta">
        <h2>Entregas por día</h2>
        <Grafica datos={datos.entregasPorDia} />
      </section>
      <section className="tarjeta">
        <h2>Envíos atrasados</h2>
        {datos.atrasados.length === 0 ? <p className="tenue">No hay envíos atrasados.</p> : (
          <div className="tabla">
            <table>
              <thead><tr><th>Guía</th><th>Destino</th><th>Estado</th><th>Entrega estimada</th><th className="numero">Días de atraso</th></tr></thead>
              <tbody>
                {datos.atrasados.map((e) => (
                  <tr key={e.id}>
                    <td><Link to={`/envios/${e.id}`} className="guia">{e.numeroGuia}</Link></td>
                    <td>{e.destino}</td>
                    <td><EstadoEtiqueta estado={e.estado} /></td>
                    <td>{fechaCorta(e.fechaEntregaEstimada)}</td>
                    <td className="numero">{e.diasAtraso}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
        {datos.totalAtrasados > datos.atrasados.length &&
          <p className="tenue">Se muestran los {datos.atrasados.length} más atrasados de {datos.totalAtrasados}.</p>}
      </section>
    </>
  )
}

/** Columnas apiladas: entregas a tiempo y tarde. */
function Grafica({ datos }: { datos: EntregaDia[] }) {
  const maximo = Math.max(4, ...datos.map((d) => d.entregados))
  const paso = Math.ceil(maximo / 4)
  const tope = paso * 4
  const cadaCuantas = Math.ceil(datos.length / 7)

  return (
    <>
      <ul className="leyenda">
        <li><i className="a-tiempo" />A tiempo</li>
        <li><i className="tarde" />Tarde</li>
      </ul>
      <div className="grafica">
        <div className="eje" aria-hidden="true">
          {[4, 3, 2, 1, 0].map((n) => <span key={n}>{n * paso}</span>)}
        </div>
        <div className="columnas">
          {datos.map((d, i) => {
            const tarde = d.entregados - d.aTiempo
            const dia = fechaCorta(d.dia, { day: 'numeric', month: 'short' })
            return (
              <div key={d.dia} className="columna" tabIndex={0} role="img"
                aria-label={`${dia}: ${d.aTiempo} a tiempo, ${tarde} tarde`}>
                <div className="pila">
                  {tarde > 0 && <i className="tarde" style={{ height: `${(tarde / tope) * 100}%` }} />}
                  {d.aTiempo > 0 && <i className="a-tiempo" style={{ height: `${(d.aTiempo / tope) * 100}%` }} />}
                </div>
                <span className="dia">{(datos.length - 1 - i) % cadaCuantas === 0 ? dia : ''}</span>
                <div className={`globo ${i > datos.length / 2 ? 'izquierda' : ''}`}>
                  <strong>{dia}</strong>
                  <span><i className="a-tiempo" />{d.aTiempo} a tiempo</span>
                  <span><i className="tarde" />{tarde} tarde</span>
                </div>
              </div>
            )
          })}
        </div>
      </div>
      <details>
        <summary>Ver datos en tabla</summary>
        <table>
          <thead><tr><th>Día</th><th className="numero">A tiempo</th><th className="numero">Tarde</th><th className="numero">Total</th></tr></thead>
          <tbody>
            {datos.map((d) => (
              <tr key={d.dia}>
                <td>{fechaCorta(d.dia)}</td><td className="numero">{d.aTiempo}</td>
                <td className="numero">{d.entregados - d.aTiempo}</td><td className="numero">{d.entregados}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </details>
    </>
  )
}
