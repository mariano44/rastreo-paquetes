import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { BrowserRouter, Link, Navigate, NavLink, Outlet, Route, Routes, useNavigate } from 'react-router'
import { guardarSesion, leerSesion } from './api'
import { Administracion } from './paginas/Administracion'
import { Clientes } from './paginas/Clientes'
import { EnvioDetallePagina } from './paginas/EnvioDetalle'
import { Envios } from './paginas/Envios'
import { NuevoEnvio } from './paginas/NuevoEnvio'
import { Entrar } from './paginas/Entrar'
import { PanelPagina } from './paginas/Panel'
import { Rastreo } from './paginas/Rastreo'
import './estilos.css'

/** Marco de las pantallas internas. Ocultar opciones es comodidad: el permiso real lo revisa la API. */
function Interno() {
  const sesion = leerSesion()
  const navegar = useNavigate()
  if (!sesion) return <Navigate to="/entrar" replace />

  return (
    <>
      <header className="barra">
        <Link to="/panel" className="marca">Rastreo</Link>
        <nav>
          <NavLink to="/panel">Panel</NavLink>
          <NavLink to="/envios">Envíos</NavLink>
          <NavLink to="/clientes">Clientes</NavLink>
          {sesion.rol === 'Administrador' && <NavLink to="/administracion">Administración</NavLink>}
        </nav>
        <span className="usuario">{sesion.nombre}</span>
        <button className="secundario" onClick={() => { guardarSesion(null); navegar('/entrar') }}>Salir</button>
      </header>
      <main><Outlet /></main>
    </>
  )
}

const SoloAdmin = () =>
  leerSesion()?.rol === 'Administrador' ? <Administracion /> : <Navigate to="/panel" replace />

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<Rastreo />} />
        <Route path="/rastreo/:guia" element={<Rastreo />} />
        <Route path="/entrar" element={<Entrar />} />
        <Route element={<Interno />}>
          <Route path="/panel" element={<PanelPagina />} />
          <Route path="/envios" element={<Envios />} />
          <Route path="/envios/nuevo" element={<NuevoEnvio />} />
          <Route path="/envios/:id" element={<EnvioDetallePagina />} />
          <Route path="/clientes" element={<Clientes />} />
          <Route path="/administracion" element={<SoloAdmin />} />
        </Route>
        <Route path="*" element={<Navigate to="/" replace />} />
      </Routes>
    </BrowserRouter>
  </StrictMode>,
)
