import type { FormEvent } from 'react'
import { Link, useNavigate, useParams } from 'react-router'
import type { Estado, RastreoPublico } from '../api'
import { Aviso, EstadoEtiqueta, fechaCorta, fechaHora, NOMBRE_ESTADO, useCarga } from '../comunes'

const PASOS: Estado[] = ['Recibido', 'EnTransito', 'EnReparto', 'Entregado']

export function Rastreo() {
  const { guia } = useParams()
  const navegar = useNavigate()

  function buscar(evento: FormEvent<HTMLFormElement>) {
    evento.preventDefault()
    const texto = String(new FormData(evento.currentTarget).get('guia')).replace(/\s/g, '').toUpperCase()
    if (texto) navegar(`/rastreo/${encodeURIComponent(texto)}`)
  }

  return (
    <>
      <header className="barra">
        <Link to="/" className="marca">Rastreo</Link>
        <Link to="/entrar" className="al-final">Acceso del personal</Link>
      </header>
      <main className="publica">
        <h1>¿Dónde está tu paquete?</h1>
        <form className="buscador" onSubmit={buscar}>
          <input key={guia} name="guia" defaultValue={guia} required maxLength={20} className="guia"
            aria-label="Número de guía" placeholder="RP…" autoComplete="off" />
          <button>Rastrear</button>
        </form>
        {guia
          ? <Resultado key={guia} guia={guia} />
          : <p className="tenue">Escribe el número de guía de tu comprobante. Empieza con RP y tiene 12 caracteres.</p>}
      </main>
    </>
  )
}

function Resultado({ guia }: { guia: string }) {
  const { datos, error } = useCarga<RastreoPublico>(`rastreo/${encodeURIComponent(guia)}`)
  if (error) return <Aviso>{error}</Aviso>
  if (!datos) return <p className="tenue">Buscando…</p>

  // Con una incidencia, el avance se queda en el último paso normal.
  const ultimo = datos.eventos.find((e) => e.estado !== 'Incidencia')
  const avance = PASOS.indexOf(ultimo?.estado ?? 'Recibido')

  return (
    <section className="tarjeta" aria-live="polite">
      <div className="encabezado">
        <div>
          <h2>{datos.ciudadOrigen} → {datos.ciudadDestino}</h2>
          <p className="guia tenue">{datos.numeroGuia}</p>
        </div>
        <EstadoEtiqueta estado={datos.estado} />
      </div>
      <ol className="pasos">
        {PASOS.map((paso, i) => (
          <li key={paso} className={i <= avance ? 'hecho' : ''} aria-current={i === avance ? 'step' : undefined}>
            {NOMBRE_ESTADO[paso]}
          </li>
        ))}
      </ol>
      <p>
        {datos.fechaEntrega
          ? <>Entregado el <strong>{fechaHora(datos.fechaEntrega)}</strong>.</>
          : <>Entrega estimada: <strong>{fechaCorta(datos.fechaEntregaEstimada)}</strong>.</>}
      </p>
      <h3>Historial</h3>
      <ol className="historial">
        {datos.eventos.map((e, i) => (
          <li key={i} className={`punto-${e.estado}`}>
            <strong>{NOMBRE_ESTADO[e.estado]}</strong>
            <span className="tenue">{fechaHora(e.fecha)}, {e.ciudad}</span>
          </li>
        ))}
      </ol>
    </section>
  )
}
