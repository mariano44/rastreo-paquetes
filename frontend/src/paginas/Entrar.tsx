import { Link, Navigate, useNavigate } from 'react-router'
import { api, guardarSesion, leerSesion, type Sesion } from '../api'
import { Campo, Formulario } from '../comunes'

export function Entrar() {
  const navegar = useNavigate()
  if (leerSesion()) return <Navigate to="/panel" replace />

  return (
    <main className="acceso">
      <Link to="/" className="marca">Rastreo</Link>
      <h1>Acceso del personal</h1>
      <Formulario boton="Entrar" alEnviar={async (campos) => {
        guardarSesion(await api<Sesion>('auth/login', campos))
        navegar('/panel')
      }}>
        <Campo etiqueta="Correo"><input name="correo" type="email" required autoComplete="username" /></Campo>
        <Campo etiqueta="Contraseña"><input name="contrasena" type="password" required autoComplete="current-password" /></Campo>
      </Formulario>
    </main>
  )
}
