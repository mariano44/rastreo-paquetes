export type Estado = 'Recibido' | 'EnTransito' | 'EnReparto' | 'Entregado' | 'Incidencia'
export type Rol = 'Administrador' | 'Operador'

export interface Sesion { token: string; nombre: string; rol: Rol }
export interface Usuario { id: number; nombre: string; correo: string; rol: Rol }
export interface Sucursal { id: number; nombre: string; ciudad: string }
export interface Cliente { id: number; nombre: string; telefono: string; correo: string | null; totalEnvios: number }
export interface EnvioResumen {
  id: number; numeroGuia: string; cliente: string; destinatarioNombre: string
  origen: string; destino: string; estado: Estado; fechaEntregaEstimada: string; atrasado: boolean
}
export interface Pagina<T> { elementos: T[]; total: number; numero: number; tamano: number }
export interface EnvioDetalle {
  id: number; numeroGuia: string; cliente: string; destinatarioNombre: string; destinatarioTelefono: string
  direccionEntrega: string; origen: string; destino: string; pesoKg: number; estado: Estado
  fechaRegistro: string; fechaEntregaEstimada: string; fechaEntrega: string | null
  eventos: { estado: Estado; fecha: string; sucursal: string; usuario: string; nota: string | null }[]
  estadosSiguientes: Estado[]
}
export interface RastreoPublico {
  numeroGuia: string; estado: Estado; ciudadOrigen: string; ciudadDestino: string
  fechaEntregaEstimada: string; fechaEntrega: string | null
  eventos: { estado: Estado; fecha: string; ciudad: string }[]
}
export interface EntregaDia { dia: string; entregados: number; aTiempo: number }
export interface Panel {
  entregasPorDia: EntregaDia[]
  atrasados: { id: number; numeroGuia: string; destino: string; estado: Estado; fechaEntregaEstimada: string; diasAtraso: number }[]
  totalAtrasados: number
  activos: number
}

const CLAVE = 'rastreo.sesion'

// sessionStorage: la sesión termina al cerrar la pestaña.
export function leerSesion(): Sesion | null {
  try {
    return JSON.parse(sessionStorage.getItem(CLAVE) ?? 'null')
  } catch {
    return null
  }
}
export function guardarSesion(sesion: Sesion | null) {
  if (sesion) sessionStorage.setItem(CLAVE, JSON.stringify(sesion))
  else sessionStorage.removeItem(CLAVE)
}

/** Llama a la API; si se pasan datos, hace POST. Lanza Error con un mensaje para el usuario. */
export async function api<T>(ruta: string, datos?: unknown): Promise<T> {
  const sesion = leerSesion()
  let respuesta: Response
  try {
    respuesta = await fetch(`/api/${ruta}`, {
      method: datos === undefined ? 'GET' : 'POST',
      headers: {
        ...(datos !== undefined && { 'Content-Type': 'application/json' }),
        ...(sesion && { Authorization: `Bearer ${sesion.token}` }),
      },
      body: datos === undefined ? undefined : JSON.stringify(datos),
    })
  } catch {
    throw new Error('No hay conexión con el servidor. Intenta de nuevo.')
  }
  if (respuesta.ok) return respuesta.json()

  if (respuesta.status === 401 && sesion) {
    guardarSesion(null)
    window.location.assign('/entrar')
  }
  if (respuesta.status === 429) throw new Error('Hiciste muchas consultas seguidas. Espera un minuto.')
  const problema = await respuesta.json().catch(() => null)
  const errores = problema?.errors ? Object.values(problema.errors as Record<string, string[]>).flat().join(' ') : ''
  throw new Error(errores || problema?.detail || 'El servidor no pudo completar la operación.')
}
