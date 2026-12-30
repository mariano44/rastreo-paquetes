import { useCallback, useEffect, useState, type FormEvent, type ReactNode } from 'react'
import { api, type Estado } from './api'

export const NOMBRE_ESTADO: Record<Estado, string> = {
  Recibido: 'Recibido',
  EnTransito: 'En tránsito',
  EnReparto: 'En reparto',
  Entregado: 'Entregado',
  Incidencia: 'Con incidencia',
}

export const EstadoEtiqueta = ({ estado }: { estado: Estado }) => (
  <span className={`estado estado-${estado}`}>{NOMBRE_ESTADO[estado]}</span>
)

// "2026-12-30" es una fecha sin hora; se arma en hora local para que no se recorra un día.
export function fechaCorta(dia: string, opciones: Intl.DateTimeFormatOptions = { day: 'numeric', month: 'short', year: 'numeric' }) {
  const [a, m, d] = dia.split('-').map(Number)
  return new Date(a, m - 1, d).toLocaleDateString('es-MX', opciones)
}
export const fechaHora = (iso: string) =>
  new Date(iso).toLocaleString('es-MX', { day: 'numeric', month: 'short', hour: 'numeric', minute: '2-digit' })

/** Carga una ruta de la API y la vuelve a pedir cuando cambia o al llamar a recargar. */
export function useCarga<T>(ruta: string) {
  const [datos, setDatos] = useState<T | null>(null)
  const [error, setError] = useState('')
  const [vuelta, setVuelta] = useState(0)

  useEffect(() => {
    let vigente = true // Evita que una respuesta vieja reemplace a una nueva.
    api<T>(ruta).then(
      (d) => { if (vigente) { setDatos(d); setError('') } },
      (e: Error) => { if (vigente) setError(e.message) },
    )
    return () => { vigente = false }
  }, [ruta, vuelta])

  return { datos, error, setDatos, recargar: useCallback(() => setVuelta((v) => v + 1), []) }
}

export const Aviso = ({ children }: { children: ReactNode }) =>
  children ? <p className="aviso" role="alert">{children}</p> : null

export const Campo = ({ etiqueta, children }: { etiqueta: string; children: ReactNode }) => (
  <label className="campo"><span>{etiqueta}</span>{children}</label>
)

/** Formulario que junta los campos por su "name", muestra errores y evita envíos dobles. */
export function Formulario({ boton, alEnviar, children, className = 'formulario' }: {
  boton: string
  alEnviar: (campos: Record<string, string>) => Promise<void>
  children: ReactNode
  className?: string
}) {
  const [error, setError] = useState('')
  const [enviando, setEnviando] = useState(false)

  async function enviar(evento: FormEvent<HTMLFormElement>) {
    evento.preventDefault()
    const formulario = evento.currentTarget
    setError('')
    setEnviando(true)
    try {
      await alEnviar(Object.fromEntries(new FormData(formulario)) as Record<string, string>)
      formulario.reset()
    } catch (e) {
      setError((e as Error).message)
    } finally {
      setEnviando(false)
    }
  }

  return (
    <form className={className} onSubmit={enviar}>
      {children}
      <Aviso>{error}</Aviso>
      <button disabled={enviando}>{enviando ? 'Espera…' : boton}</button>
    </form>
  )
}
